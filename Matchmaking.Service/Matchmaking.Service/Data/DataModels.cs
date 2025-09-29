
using System.Collections.Generic;

namespace Matchmaking.Service.Data
{
    internal record MatchInformationRequestData(string UserId);
    internal record MatchInformationResponseData(string MatchId, List<string> UserIds)
    {
        public static readonly MatchInformationResponseData Empty = new MatchInformationResponseData(string.Empty, new List<string>(0));
    }
    internal record MatchStorageData(bool HasRecord, MatchInformationResponseData MatchResponseData);
    internal record MatchSearchRequestData (string Query, string UserId, Dictionary<string, string>? Filters);
    internal record MatchSearchResponseData(string Status, string Topic, MatchSearchRequestData Message);

}
