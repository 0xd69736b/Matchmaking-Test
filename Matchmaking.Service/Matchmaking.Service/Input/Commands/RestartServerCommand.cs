using Matchmaking.Service.Communication;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Matchmaking.Service.Input.Commands
{
    internal class RestartServerCommand : ICommand
    {
        private readonly HttpRequestListener listener;
        private readonly CancellationTokenSource cts;
        private readonly KafkaConsumerHost consumerHost;

        public RestartServerCommand(HttpRequestListener listener, CancellationTokenSource cts, KafkaConsumerHost consumerHost)
        {
            this.listener = listener;
            this.cts = cts;
            this.consumerHost = consumerHost;
        }

        public async Task Execute()
        {
            Console.WriteLine("Restarting server...");
            consumerHost.Stop();
            listener.Stop();
            await Task.Delay(100);
            await listener.StartAsync(cts.Token);
            await consumerHost.StartAsync(cts.Token);
        }
    }
}
