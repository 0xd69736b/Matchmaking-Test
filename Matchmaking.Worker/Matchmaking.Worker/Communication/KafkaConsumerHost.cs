using Confluent.Kafka;
using Matchmaking.Worker.Kafka;
using Matchmaking.Worker.Settings;
using System.Threading.Channels;

namespace Matchmaking.Worker.Communication
{
    internal class KafkaConsumerHost
    {
        private readonly KafkaSettings settings;
        private readonly KafkaHost kafkaHost;
        private ITopicHandler topicHandler;

        private IConsumer<Ignore, string>? consumer;
        private CancellationTokenSource? linkedCts;
        private Task? loopTask;

        public bool IsRunning => loopTask is { IsCompleted: false };
        public Task? Task => loopTask;

        public KafkaConsumerHost(KafkaSettings settings, KafkaHost kafkaHost, ChannelWriter<string> writer)
        {
            this.settings = settings;
            this.kafkaHost = kafkaHost;
            topicHandler = new MatchmakingRequestHandler(settings.RequestTopic, writer);
        }

        public Task StartAsync(CancellationToken externalToken)
        {
            if (settings is null)
                throw new InvalidOperationException("Kafka config is not set.");

            if (IsRunning) return loopTask!;

            linkedCts = CancellationTokenSource.CreateLinkedTokenSource(externalToken);
            var token = linkedCts.Token;

            consumer = kafkaHost.CreateConsumer(settings);
            consumer.Subscribe(settings.RequestTopic);

            Console.WriteLine($"[KafkaConsumer] Start: group='{settings.GroupId}', topic='{settings.RequestTopic}'");

            loopTask = StartConsumeLoopAsync(token);
            return loopTask!;
        }

        public void Stop()
        {
            if (!IsRunning) 
                return;
            Console.WriteLine("[KafkaConsumer] Stopping...");
            try { linkedCts?.Cancel(); } catch { /* ignore */ }
        }

        private Task StartConsumeLoopAsync(CancellationToken token) => Task.Run(() => ConsumeLoopAsync(token), token);


        private async Task ConsumeLoopAsync(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        var cr = consumer!.Consume(token);
                        await topicHandler.HandleAsync(cr, token);
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                    catch (ConsumeException ex)
                    {
                        Console.WriteLine($"[KafkaConsumer] Consume error: {ex.Error.Reason}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[KafkaConsumer] Unexpected error: {ex.Message}");
                    }
                }
            }
            finally
            {
                try { consumer?.Close(); } catch { /* ignore */ }
                consumer?.Dispose();
                consumer = null;
                Console.WriteLine("[KafkaConsumer] Stopped.");
            }
        }
    }
}
