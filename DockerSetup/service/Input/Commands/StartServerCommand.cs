using Matchmaking.Service.Communication;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Matchmaking.Service.Input.Commands
{
    internal class StartServerCommand : ICommand
    {
        private readonly HttpRequestListener listener;
        private readonly KafkaConsumerHost consumerHost;
        private readonly CancellationTokenSource cts;

        public StartServerCommand(HttpRequestListener listener, CancellationTokenSource cts, KafkaConsumerHost consumerHost) 
        {
            this.listener = listener;
            this.cts = cts;
            this.consumerHost = consumerHost;
        }


        public async Task Execute()
        {
            Console.WriteLine("Starting server...");
            await listener.StartAsync(cts.Token);
            await consumerHost.StartAsync(cts.Token);
        }
    }
}
