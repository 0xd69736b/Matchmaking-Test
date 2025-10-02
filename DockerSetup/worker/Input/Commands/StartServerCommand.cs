using Matchmaking.Worker.Communication;

namespace Matchmaking.Worker.Input.Commands
{
    internal class StartServerCommand : ICommand
    {
        private readonly WorkerHost workerHost;
        private readonly KafkaConsumerHost consumerHost;
        private readonly CancellationTokenSource cts;

        public StartServerCommand(WorkerHost workerHost, CancellationTokenSource cts, KafkaConsumerHost consumerHost) 
        {
            this.workerHost = workerHost;
            this.cts = cts;
            this.consumerHost = consumerHost;
        }


        public async Task Execute()
        {
            Console.WriteLine("Starting server...");
            await workerHost.StartAsync(cts.Token);
            await consumerHost.StartAsync(cts.Token);
        }
    }
}
