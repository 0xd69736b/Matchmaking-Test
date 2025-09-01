using System;
using System.Threading;
using System.Threading.Tasks;

namespace Matchmaking.Service
{
    class InputProcessor
    {
        private readonly CancellationToken cts = new CancellationToken();
        public Task StartReadingAsync(Func<string, Task> onInput)
        {

            cts.
            return Task.Run(async () =>
            {
                while (!_cts.Token.IsCancellationRequested)
                {
                    string? line = Console.ReadLine();
                    if (line == null) break;

                    await onInput(line);
                }
            }, cts.Token);
        }

        /// <summary>
        /// Stops the reading loop.
        /// </summary>
        public void Stop() => cts.Cancel();
    }
}
