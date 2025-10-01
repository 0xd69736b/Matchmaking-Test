using Matchmaking.Service.Communication;
using Matchmaking.Worker.Storage;
using StackExchange.Redis;

namespace Matchmaking.Service.Storage
{
    internal class RedisStorage : IStorage
    {
        private readonly IDatabase db;
        private readonly string queueKey;
        private readonly string setKey;

        public RedisStorage(RedisHost redisHost)
        {
            db = redisHost.Db;
            string p = redisHost.Prefix.TrimEnd(':');
            queueKey = $"{p}:pool:queue";
            setKey = $"{p}:pool:set";
        }

        public async Task<bool> AddUserAsync(string userId)
        {
            if(string.IsNullOrWhiteSpace(userId))
                return false;

            if(await db.SetAddAsync(setKey, userId).ConfigureAwait(false))
            {
                await db.ListLeftPushAsync(queueKey, userId).ConfigureAwait(false);
                return true;
            }

            return false;
        }

        public async Task<long> PendingCountAsync()
        {
            return await db.ListLengthAsync(queueKey);
        }

        public async Task<List<string>> TryPopBatchAsync(int count)
        {
            if (count <= 0)
                return new List<string>();

            ITransaction tran = db.CreateTransaction();
            tran.AddCondition(Condition.ListLengthGreaterThan(queueKey, count - 1));

            // Queue RPOP commands (they execute atomically upon EXEC)
            Task<RedisValue>[] pops = new Task<RedisValue>[count];
            for (int i = 0; i < count; i++)
                pops[i] = tran.ListRightPopAsync(queueKey);

            // Attempt to commit the transaction
            bool committed = await tran.ExecuteAsync().ConfigureAwait(false);
            if (!committed)
            {
                // Not enough items or list changed concurrently — treat as "no batch available"
                return new List<string>(0);
            }

            // Gather popped values
            List<string> users = new List<string>(count);
            for (int i = 0; i < count; i++)
            {
                RedisValue rv = await pops[i].ConfigureAwait(false);
                if (!rv.IsNullOrEmpty) users.Add(rv.ToString());
            }

            if (users.Count == 0) return users;

            // Remove from dedupe set (outside the transaction; OK for our semantics)
            IBatch batch = db.CreateBatch();
            List<Task> sremTasks = new List<Task>(users.Count);
            foreach (string u in users)
                sremTasks.Add(batch.SetRemoveAsync(setKey, u));
            batch.Execute();
            await Task.WhenAll(sremTasks).ConfigureAwait(false);

            return users;
        }
    }
}