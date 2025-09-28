using Confluent.Kafka;
using Matchmaking.Service.Data;
using System;
using System.Collections.Concurrent;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Matchmaking.Service.Endpoints.MatchRequest
{
    internal class ThrottledMatchRequestQueue : IMatchRequestPublisher
    {
        private readonly IProducer<Null, string> producer;
        private readonly string topic;
        private readonly ConcurrentQueue<MatchSearchRequestData> queue = new();
        private readonly PeriodicTimer timer;
        private readonly CancellationTokenSource cts = new();
        private readonly Task worker;

        /// <param name="period">Интервал публикации (например, 100 мс)</param>
        /// <param name="rejectOnOverflow">true = бросать исключение при переполнении; false = можно реализовать drop-oldest</param>
        public ThrottledMatchRequestQueue(
            IProducer<Null, string> producer,
            string topic,
            TimeSpan period)
        {
            this.producer = producer;
            this.topic = topic;
            timer = new PeriodicTimer(period);
            worker = Task.Run(LoopAsync);
        }

        public Task PublishAsync(MatchSearchRequestData request, CancellationToken ct = default)
        {
            queue.Enqueue(request);
            return Task.CompletedTask; // быстрый ответ эндпоинту
        }

        private async Task LoopAsync()
        {
            try
            {
                while (await timer.WaitForNextTickAsync(cts.Token))
                {
                    if (queue.TryDequeue(out var req))
                    {
                        try
                        {
                            var json = JsonSerializer.Serialize(req);
                            await producer.ProduceAsync(topic, new Message<Null, string> { Value = json }, cts.Token);
                        }
                        catch (OperationCanceledException) { /* shutdown */ }
                        catch (Exception ex)
                        {
                            // логируем и продолжаем следующий тик
                            Console.WriteLine($"[Publisher] Produce error: {ex.Message}");
                        }
                    }
                }
            }
            catch (OperationCanceledException) { /* shutdown */ }
        }

        public async ValueTask DisposeAsync()
        {
            cts.Cancel();
            timer.Dispose();
            try { await worker.ConfigureAwait(false); } catch { /* ignore */ }
            cts.Dispose();
        }
    }
}
