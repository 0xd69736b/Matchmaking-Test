using Matchmaking.Service.Data;
using System.Threading;
using System.Threading.Tasks;

namespace Matchmaking.Service.Storage
{
    internal interface IStorage
    {
        Task<MatchStorageData> GetMatchByUserAsync(string userId, CancellationToken ct = default);
    }
}
