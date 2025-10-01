using Matchmaking.Service.Data;
using StackExchange.Redis;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Matchmaking.Service.Storage
{
    internal class RedisStorage : IStorage
    {
        private readonly IDatabase db;
        private readonly string prefix;

        public RedisStorage(IDatabase db, string prefix)
        {
            this.db = db;
            this.prefix = prefix.TrimEnd(':');
        }


        public async Task<MatchStorageData> GetMatchByUserAsync(string userId, CancellationToken ct = default)
        {
            // 1) Находим matchId по userId
            var matchIdKey = $"{prefix}:user:{userId}";
            RedisValue matchId = await db.StringGetAsync(matchIdKey);
            if (matchId.IsNullOrEmpty)
                return new MatchStorageData(false, MatchInformationResponseData.Empty);

            // 2) Пытаемся достать полные данные матча (JSON)
            var dataKey = $"{prefix}:data:{matchId}";
            RedisValue dataJson = await db.StringGetAsync(dataKey);

            MatchInformationResponseData? data = null;

            if (!dataJson.IsNullOrEmpty)
            {
                try
                {
                    data = JsonSerializer.Deserialize<MatchInformationResponseData>(dataJson!);
                }
                catch
                {
                    // Если формат неожиданный — fallback к минимальному ответу
                }
            }

            // 3) Fallback: если JSON отсутствует, можно попытаться взять состав участников из множества
            if (data is null)
            {
                var setKey = $"{prefix}:users:{matchId}";
                var members = await db.SetMembersAsync(setKey);
                if (members is not null && members.Length > 0)
                {
                    data = new MatchInformationResponseData(matchId!, members.Select(m => (string)m!).ToList());
                }
                else
                {
                    // Минимальный ответ — только matchId
                    data = new MatchInformationResponseData(matchId!, new List<string>());
                }
            }

            return new MatchStorageData(true, data);
        }
    }
}
