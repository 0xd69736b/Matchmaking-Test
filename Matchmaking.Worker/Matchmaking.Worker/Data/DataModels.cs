

namespace Matchmaking.Worker.Data
{
    internal record MatchMakingRequestData(string UserId);
    internal record MatchmakingCompleteData(string MatchId, List<string> UserIds);
    internal record MatchStorageData(bool HasRecord, MatchmakingCompleteData CompleteData);

}
