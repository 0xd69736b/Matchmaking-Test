
using Confluent.Kafka;
using Matchmaking.Worker.Settings;
using System.Threading.Channels;

namespace Matchmaking.Worker.Communication
{
    internal class WorkerHost
    {
        private readonly MatchmakingWorker worker;
        private CancellationTokenSource? _linkedCts;
        private Task? _loopTask;

        public ChannelWriter<string> Writer => worker.Writer;
        public bool IsRunning => _loopTask is { IsCompleted: false };
        public Task? Task => _loopTask;


        public WorkerHost(AppSettings appSettings, IProducer<Null, string> producer)
        {
            worker = new MatchmakingWorker(appSettings, producer, appSettings.InboxCapacity);
        }

        public Task StartAsync(CancellationToken externalToken)
        {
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
