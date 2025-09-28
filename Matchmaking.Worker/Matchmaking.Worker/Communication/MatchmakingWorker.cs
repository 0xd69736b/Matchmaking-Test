using Confluent.Kafka;
using Matchmaking.Worker.Data;
using Matchmaking.Worker.Settings;
using System.Text.Json;
using System.Threading.Channels;

namespace Matchmaking.Worker.Communication
{
    internal class MatchmakingWorker
    {
        private readonly AppSettings appSettings;
        private readonly IProducer<Null, string> producer;

        private readonly Channel<string> inbox;
        private readonly Queue<string> pool = new();
        private readonly HashSet<string> inPool = new();

        public ChannelWriter<string> Writer => inbox.Writer;

        public MatchmakingWorker(AppSettings appSettings, IProducer<Null, string> producer, int inboxCapacity)
        {
            this.appSettings = appSettings;
            this.producer = producer;

            inbox = (inboxCapacity > 0)
                ? Channel.CreateBounded<string>(new BoundedChannelOptions(inboxCapacity)
                {
                    FullMode = BoundedChannelFullMode.Wait,
                    SingleReader = true,
                    SingleWriter = false
                })
                : Channel.CreateUnbounded<string>(new UnboundedChannelOptions
                {
                    SingleReader = true,
                    SingleWriter = false
                });
        }


        public async Task RunAsync(CancellationToken ct)
        {
            Console.WriteLine($"[Worker] PlayersPerMatch={appSettings.PlayersPerMatch}; producing '{appSettings.KafkaSettings.CompleteTopic}'");

            int playersPerMatch = appSettings.PlayersPerMatch;


            try
            {
                await foreach (var userId in inbox.Reader.ReadAllAsync(ct))
                {
                    if (inPool.Add(userId))
                    {
                        pool.Enqueue(userId);
                        Console.WriteLine($"[Worker] + Enqueued: {userId} (pool={pool.Count})");
                    }
                    else
                    {
                        Console.WriteLine($"[Worker] ~ Duplicate ignored: {userId}");
                    }

                    while (pool.Count >= playersPerMatch)
                    {
                        List<string> users = new List<string>(playersPerMatch);
                        for (int i = 0; i < playersPerMatch; i++)
                        {
                            string u = pool.Dequeue();
                            inPool.Remove(u);
                            users.Add(u);
                        }

                        string matchId = Guid.NewGuid().ToString();
                        MatchmakingCompleteData evt = new MatchmakingCompleteData(matchId, users);
                        string json = JsonSerializer.Serialize(evt);

                        producer.Produce(appSettings.KafkaSettings.CompleteTopic, new Message<Null, string> { Value = json });
                        Console.WriteLine($"[Worker] ✓ Match created: {matchId} -> [{string.Join(",", users)}]");
                    }
                }
            }
            catch (OperationCanceledException) { /* graceful */ }
            finally
            {
                Console.WriteLine("[Worker] Matcher stopped.");
            }
        }
    }
}
