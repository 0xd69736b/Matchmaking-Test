using Matchmaking.Worker.Communication;

namespace Matchmaking.Worker.Input.Commands
{
    internal class StopServerCommand : ICommand
    {
        private readonly WorkerHost workerHost;
        private readonly KafkaConsumerHost consumerHost;

        public StopServerCommand(WorkerHost workerHost, KafkaConsumerHost consumerHost)
        {
            this.workerHost = workerHost;
            this.consumerHost = consumerHost;
        }

        public Task Execute()
        {
            Console.WriteLine("Stopping server...");
            consumerHost.Stop();
            workerHost.Stop();
            return Task.CompletedTask;
        }
    }
}
