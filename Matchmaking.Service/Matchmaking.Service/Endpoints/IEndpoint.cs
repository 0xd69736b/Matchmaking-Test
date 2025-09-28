using System;
using System.Net;
using System.Threading.Tasks;

namespace Matchmaking.Service.Endpoints
{
    internal interface IEndpoint : IAsyncDisposable
    {
        public string Path { get; }
        public string Method { get; }
        public Task HandleAsync(HttpListenerContext context);

    }
}
