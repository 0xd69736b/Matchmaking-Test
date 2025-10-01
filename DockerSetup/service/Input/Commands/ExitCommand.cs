using Matchmaking.Service.Communication;
using System;
using System.Threading;
using System.Threading.Tasks;


namespace Matchmaking.Service.Input.Commands
{
    internal class ExitCommand : ICommand
    {
        private CancellationTokenSource cts;
        private HttpRequestListener requestListener;
        private KafkaConsumerHost consumerHost;

        public ExitCommand(CancellationTokenSource cts, HttpRequestListener requestListener, KafkaConsumerHost consumerHost)
        {
            this.cts = cts;
            this.requestListener = requestListener;
            this.consumerHost = consumerHost;
        }

        public Task Execute()
        {
            Console.WriteLine("Shutting down...");
            consumerHost.Stop();
            requestListener.Stop();
            cts.Cancel();
            return Task.CompletedTask;
        }
    }
}
