using Matchmaking.Worker.Communication;

namespace Matchmaking.Worker.Input.Commands
{
    internal class RestartServerCommand : ICommand
    {
        private readonly WorkerHost workerHost;
        private readonly CancellationTokenSource cts;
        private readonly KafkaConsumerHost consumerHost;

        public RestartServerCommand(WorkerHost workerHost, CancellationTokenSource cts, KafkaConsumerHost consumerHost)
        {
            this.workerHost = workerHost;
            this.cts = cts;
            this.consumerHost = consumerHost;
        }

        public async Task Execute()
        {
            Console.WriteLine("Restarting server...");
            consumerHost.Stop();
            workerHost.Stop();
            await Task.Delay(100);
            await workerHost.StartAsync(cts.Token);
            await consumerHost.StartAsync(cts.Token);
        }
    }
}
