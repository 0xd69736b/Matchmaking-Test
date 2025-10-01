using Confluent.Kafka;
using Matchmaking.Service.Data;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Matchmaking.Service.Kafka
{
    internal class MatchmakingCompleteHandler : ITopicHandler
    {
        public string Topic => "matchmaking.complete";


        private readonly IDatabase db;
        private readonly string prefix;

        public MatchmakingCompleteHandler(IDatabase db, string keyPrefix)
        {
            this.db = db;
            prefix = keyPrefix.TrimEnd(':');
        }


        public async Task HandleAsync(ConsumeResult<Ignore, string> message, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(message.Message.Value))
            {
                Console.WriteLine("[matchmaking.complete] Empty message");
                return;
            }

            MatchInformationResponseData? evt;
            try
            {
                evt = JsonSerializer.Deserialize<MatchInformationResponseData>(
                    message.Message.Value,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[matchmaking.complete] JSON parse error: {ex.Message}");
                return;
            }

            if (evt is null || string.IsNullOrWhiteSpace(evt.MatchId))
            {
                Console.WriteLine("[matchmaking.complete] Missing matchId");
                return;
            }

            // Пишем полные данные матча
            var dataKey = $"{prefix}:data:{evt.MatchId}";
            var dataJson = JsonSerializer.Serialize(evt);
            await db.StringSetAsync(dataKey, dataJson);

            // Обновляем привязку userId -> matchId и множество участников
            if (evt.UserIds is not null)
            {
                var usersSetKey = $"{prefix}:users:{evt.MatchId}";
                var entries = new List<Task>(evt.UserIds.Count);

                foreach (var uid in evt.UserIds)
                {
                    if (string.IsNullOrWhiteSpace(uid)) continue;

                    var userKey = $"{prefix}:user:{uid}";
                    entries.Add(db.StringSetAsync(userKey, evt.MatchId));
                    entries.Add(db.SetAddAsync(usersSetKey, uid));
                }

                await Task.WhenAll(entries);
            }

            Console.WriteLine($"[matchmaking.complete] Stored match '{evt.MatchId}' for {evt.UserIds?.Count ?? 0} user(s).");
        }
    }
}
