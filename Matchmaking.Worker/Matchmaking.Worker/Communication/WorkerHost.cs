using Confluent.Kafka;
using Matchmaking.Worker.Settings;
using Matchmaking.Worker.Storage;

namespace Matchmaking.Worker.Communication
{
    internal class WorkerHost
    {
        private readonly MatchmakingWorker worker;
        private CancellationTokenSource? _linkedCts;
        private Task? _loopTask;

        public bool IsRunning => _loopTask is { IsCompleted: false };
        public Task? Task => _loopTask;
        public MatchmakingWorker Worker => worker;


        public WorkerHost(AppSettings appSettings, IProducer<Null, string> producer, IStorage storage)
        {
            worker = new MatchmakingWorker(appSettings, producer, storage);
        }

        public Task StartAsync(CancellationToken externalToken)
        {
            Console.WriteLine($"[WorkerHost] start async");

            if (IsRunning) return _loopTask!;
            _linkedCts = CancellationTokenSource.CreateLinkedTokenSource(externalToken);
            var token = _linkedCts.Token;
            _loopTask = worker.RunAsync(token);
            return _loopTask!;
        }

        public void Stop()
        {
            if (!IsRunning) return;
            try { _linkedCts?.Cancel(); } catch { /* ignore */ }
        }
    }
}
