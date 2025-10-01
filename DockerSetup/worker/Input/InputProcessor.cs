using Matchmaking.Worker.Communication;
using Matchmaking.Worker.Input.Commands;

namespace Matchmaking.Worker.Input
{
    class InputProcessor
    {
        private readonly CancellationTokenSource cts;
        private Dictionary<string, ICommand> commands;

        public InputProcessor(CancellationTokenSource cts, WorkerHost workerHost, KafkaConsumerHost consumerHost)
        {
            this.cts = cts;
            commands = new Dictionary<string, ICommand>(StringComparer.OrdinalIgnoreCase)
            {
                {"exit", new ExitCommand(cts, workerHost, consumerHost)},
                {"stop", new StopServerCommand(workerHost, consumerHost)},
                {"start", new StartServerCommand(workerHost, cts, consumerHost)},
                { "restart", new RestartServerCommand(workerHost, cts, consumerHost)}
            };
        }

        public Task StartReadingAsync()
        {
            return Task.Run(ReaderTask, cts.Token);

        }

        private async Task ReaderTask()
        {
            string? line;
            while (!cts.Token.IsCancellationRequested)
            {
                try
                {
                    line = Console.ReadLine();
                }
                catch (Exception)
                {
                    await Task.Delay(300, cts.Token);
                    continue;
                }

                if (line is null)
                {
                    await Task.Delay(300, cts.Token);
                    continue;
                }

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
