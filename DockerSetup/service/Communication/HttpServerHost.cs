using Confluent.Kafka;
using Matchmaking.Service.Endpoints;
using Matchmaking.Service.Settings;
using Matchmaking.Service.Storage;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Matchmaking.Service.Communication
{
    internal class HttpServerHost : IAsyncDisposable
    {
        private readonly AppSettings settings;
        private readonly IProducer<Null, string> producer;
        private readonly HttpRequestListener listener;
        private readonly RequestHandler handler;

        public HttpServerHost(AppSettings settings, IProducer<Null, string> producer, IStorage matchesStorage)
        {
            this.settings = settings;
            this.producer = producer;


            handler = new RequestHandler();
            handler.RegisterEndpoint(new MatchSearchRequest(settings.KafkaSettings.ProduceTopic, settings.MinRequestPeriodMs, producer));
            handler.RegisterEndpoint(new RetrieveMatchInformation(matchesStorage));

            listener = new HttpRequestListener(settings, handler);
        }

        public Task StartAsync(CancellationToken token) => listener.StartAsync(token);

        public void Stop() => listener.Stop();

        public async ValueTask DisposeAsync()
        {
            await listener.DisposeAsync();
            await handler.DisposeAsync();
        }

        public HttpRequestListener Listener => listener;

    }
}
