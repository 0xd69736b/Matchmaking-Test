using Matchmaking.Service.Settings;
using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace Matchmaking.Service.Communication
{
    internal class HttpRequestListener: IAsyncDisposable
    {
        private readonly HttpListener listener = new();
        private readonly RequestHandler handler;
        private readonly AppSettings settings;

        public HttpRequestListener(AppSettings settings, RequestHandler handler)
        {
            this.settings = settings;
            this.handler = handler;

            string host = (settings.ServerSettings.Ip is "0.0.0.0" or "*" or "+") ? "+" : settings.ServerSettings.Ip;
            string urlPrefix = $"http://{host}:{this.settings.ServerSettings.Port}/";
            listener.Prefixes.Clear();
            listener.Prefixes.Add(urlPrefix);
        }

        public async Task StartAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                listener.Start();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[HttpRequestListener] {ex}");
                return;
            }

            Console.WriteLine($"Server running at http://{settings.ServerSettings.Ip}:{settings.ServerSettings.Port}/");
            Console.WriteLine("Listening...");

            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    HttpListenerContext ctx = await listener.GetContextAsync().ConfigureAwait(false);
                    _ = Task.Run(() => handler.HandleAsync(ctx), CancellationToken.None);
                }
                catch (HttpListenerException)
                { break; }
                catch (ObjectDisposedException)
                { break; }
                catch (Exception ex)
                {
                    Console.WriteLine($"[HttpRequestListener] accept error: {ex.Message}");
                    continue;
                }
            }
        }

        public void Stop()
        {
            listener.Stop();
        }

        public async ValueTask DisposeAsync()
        {
            Stop();
            await Task.Yield();
            try
            {
                listener.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[HttpRequestListener] {ex.Message}");
            }
        }
    }
}
