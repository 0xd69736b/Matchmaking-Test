using Matchmaking.Service.Data;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Matchmaking.Service.Storage
{
    internal class DemoStorage : IStorage
    {
        private readonly string matchId = "45ae548e-d72f-438d-bf1a-f1692a699a81";
        private readonly HashSet<string> usersInMatch = new HashSet<string>()
        {
            "user_1",
            "user_2",
            "user_3"
        };

        public Task<MatchStorageData> GetMatchByUserAsync(string userId, CancellationToken ct = default)
        {
            if (!usersInMatch.Contains(userId))
                return Task.FromResult<MatchStorageData>(new MatchStorageData(HasRecord: false, MatchInformationResponseData.Empty));

            MatchInformationResponseData response = new MatchInformationResponseData(matchId, new List<string>(usersInMatch));

            return Task.FromResult<MatchStorageData>(new MatchStorageData(HasRecord: false, MatchResponseData: response));
        }
    }
}
