using Matchmaking.Service.Communication;
using System;
using System.Threading.Tasks;

namespace Matchmaking.Service.Input.Commands
{
    internal class StopServerCommand : ICommand
    {
        private readonly HttpRequestListener listener;
        private readonly KafkaConsumerHost consumerHost;

        public StopServerCommand(HttpRequestListener listener, KafkaConsumerHost consumerHost)
        {
            this.listener = listener;
            this.consumerHost = consumerHost;
        }

        public Task Execute()
        {
            Console.WriteLine("Stopping server...");
            consumerHost.Stop();
            listener.Stop();
            return Task.CompletedTask;
        }
    }
}
