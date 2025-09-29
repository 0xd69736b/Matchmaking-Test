using Confluent.Kafka;
using Matchmaking.Service.Kafka;
using Matchmaking.Service.Settings;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Matchmaking.Service.Communication
{
    internal class KafkaConsumerHost
    {
        private readonly KafkaSettings settings;
        private readonly KafkaHost kafkaHost;

        private IConsumer<Ignore, string>? consumer;
        private CancellationTokenSource? linkedCts;
        private Task? loopTask;
        private ITopicHandler matchCompleteHandler;
        private RedisHost redisHost;

        public bool IsRunning => loopTask is { IsCompleted: false };
        public Task? Task => loopTask;

        public KafkaConsumerHost(KafkaSettings settings, KafkaHost kafkaHost, RedisHost redisHost)
        {
            this.settings = settings;
            this.kafkaHost = kafkaHost;
            this.redisHost = redisHost;
            matchCompleteHandler = new MatchmakingCompleteHandler(redisHost.Db, redisHost.Prefix);
        }

        public Task StartAsync(CancellationToken externalToken)
        {
            if (settings is null)
                throw new InvalidOperationException("KafkaConsumer config is not set.");

            if (IsRunning) return loopTask!;

            linkedCts = CancellationTokenSource.CreateLinkedTokenSource(externalToken);
            var token = linkedCts.Token;

            consumer = kafkaHost.CreateConsumer(settings);
            consumer.Subscribe(settings.CompleteTopic);

            Console.WriteLine($"[KafkaConsumer] Start: group='{settings.GroupId}', topic='{settings.CompleteTopic}'");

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
                        ConsumeResult<Ignore, string> cr = consumer!.Consume(token);
                        await matchCompleteHandler.HandleAsync(cr, token);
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
