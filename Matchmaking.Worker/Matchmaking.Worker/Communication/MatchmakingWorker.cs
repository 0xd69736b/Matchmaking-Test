using Confluent.Kafka;
using Matchmaking.Worker.Data;
using Matchmaking.Worker.Settings;
using Matchmaking.Worker.Storage;
using System.Text.Json;

namespace Matchmaking.Worker.Communication
{
    internal class MatchmakingWorker
    {
        private readonly AppSettings appSettings;
        private readonly IProducer<Null, string> producer;
        private readonly IStorage storage;

        public MatchmakingWorker(AppSettings appSettings, IProducer<Null, string> producer, IStorage storage)
        {
            this.appSettings = appSettings;
            this.producer = producer;
            this.storage = storage;            
        }


        public async Task RunAsync(CancellationToken ct)
        {
            Console.WriteLine($"[Worker] PlayersPerMatch={appSettings.PlayersPerMatch}; producing '{appSettings.KafkaSettings.CompleteTopic}'");

            int playersPerMatch = appSettings.PlayersPerMatch;


            try
            {
                while (!ct.IsCancellationRequested)
                {

                    while (true)
                    {
                        List<string> users = await storage.TryPopBatchAsync(playersPerMatch);
                        if (users.Count == 0)
                        {
                            break;
                        }

                        string matchId = Guid.NewGuid().ToString();
                        MatchmakingCompleteData evt = new MatchmakingCompleteData(matchId, users);
                        string json = JsonSerializer.Serialize(evt);

                        producer.Produce(appSettings.KafkaSettings.CompleteTopic, new Message<Null, string> { Value = json });
                        Console.WriteLine($"[Worker] ✓ Match created: {matchId} -> [{string.Join(",", users)}]");
                    }

                    await Task.Delay(50, ct);
                }
            }
            catch (OperationCanceledException) { /* graceful */ }
            finally
            {
                Console.WriteLine("[Worker] Matcher stopped.");
            }
        }

        public async Task EnqueueUserAsync(string userId, CancellationToken ct)
        {
            bool added = await storage.AddUserAsync(userId);
            if (added)
                Console.WriteLine($"[Worker] + Enqueued: {userId}");
            else
                Console.WriteLine($"[Worker] ~ Duplicate ignored: {userId}");
        }
    }
}
