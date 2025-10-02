using Matchmaking.Service.Data;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Matchmaking.Service.Endpoints.MatchRequest
{
    internal interface IMatchRequestPublisher : IAsyncDisposable
    {
        Task PublishAsync(MatchSearchRequestData request, CancellationToken ct = default);
    }
}
