using Matchmaking.Worker.Communication;


namespace Matchmaking.Worker.Input.Commands
{
    internal class ExitCommand : ICommand
    {
        private CancellationTokenSource cts;
        private WorkerHost workerHost;
        private KafkaConsumerHost consumerHost;

        public ExitCommand(CancellationTokenSource cts, WorkerHost workerHost, KafkaConsumerHost consumerHost)
        {
            this.cts = cts;
            this.workerHost = workerHost;
            this.consumerHost = consumerHost;
        }

        public Task Execute()
        {
            Console.WriteLine("Shutting down...");
            consumerHost.Stop();
            workerHost.Stop();
            cts.Cancel();
            return Task.CompletedTask;
        }
    }
}
