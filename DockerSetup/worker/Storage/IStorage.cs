using Matchmaking.Worker.Data;

namespace Matchmaking.Worker.Storage
{
    internal interface IStorage
    {
        Task<bool> AddUserAsync(string userId);
        Task<List<string>> TryPopBatchAsync(int count);
        Task<long> PendingCountAsync();
    }
}
