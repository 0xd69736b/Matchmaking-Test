using Matchmaking.Service.Communication;
using Matchmaking.Service.Input.Commands;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Matchmaking.Service.Input
{
    class InputProcessor
    {
        private readonly CancellationTokenSource cts;
        private Dictionary<string, ICommand> commands;

        public InputProcessor(CancellationTokenSource cts, HttpRequestListener listener, KafkaConsumerHost consumerHost)
        {
            this.cts = cts;
            commands = new Dictionary<string, ICommand>(StringComparer.OrdinalIgnoreCase)
            {
                {"exit", new ExitCommand(cts, listener, consumerHost)},
                {"stop", new StopServerCommand(listener, consumerHost)},
                {"start", new StartServerCommand(listener, cts, consumerHost)},
                { "restart", new RestartServerCommand(listener, cts, consumerHost)}
            };
        }

        public async Task StartReadingAsync()
        {
            while (!cts.Token.IsCancellationRequested)
            {
                string? line = await Console.In.ReadLineAsync();
                if (line == null)
                    continue;

                await ProcessCommand(line.Trim());
            }

        }

        public void Stop() => cts.Cancel();

        private async Task ProcessCommand(string command)
        {
            if (!commands.ContainsKey(command))
            {
                Console.WriteLine($"Unsupported command: {command}");
                return;
            }

            await commands[command].Execute();
        }
    }
}
