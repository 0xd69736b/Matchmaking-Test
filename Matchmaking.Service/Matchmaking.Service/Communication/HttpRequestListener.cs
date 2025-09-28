using Matchmaking.Service.Settings;
using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace Matchmaking.Service.Communication
{
    internal class HttpRequestListener
    {
        private readonly HttpListener listener = new();
        private readonly RequestHandler handler;
        private readonly AppSettings settings;
        private bool _isRunning;

        public HttpRequestListener(AppSettings settings, RequestHandler handler)
        {
            this.settings = settings;
            this.handler = handler;

            string urlPrefix = $"http://{this.settings.ServerSettings.Ip}:{this.settings.ServerSettings.Port}/";
            listener.Prefixes.Add(urlPrefix);
        }

        public async Task StartAsync(CancellationToken cancellationToken = default)
        {
            if(_isRunning)
            {
                return;
            }

            listener.Start();
            _isRunning = true;

            Console.WriteLine($"Server running at http://{settings.ServerSettings.Ip} : {settings.ServerSettings.Port}/");
            Console.WriteLine("Listening...");

            while (_isRunning && !cancellationToken.IsCancellationRequested)
            {
                try
                {
                    var context = await listener.GetContextAsync();
                    _ = Task.Run(async () => await handler.HandleAsync(context), cancellationToken);
                }
                catch (HttpListenerException)
                {
                    break; // listener stopped
                }
            }
        }

        public void Stop()
        {
            _isRunning = false;
            listener.Stop();
        }
    }
}
