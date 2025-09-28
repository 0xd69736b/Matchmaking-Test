using System.Collections.Generic;

namespace Matchmaking.Worker.Data
{
    internal record MatchMakingRequestData(string UserId);
    internal record MatchmakingCompleteData(string MatchId, List<string> UserIds);
    
}
