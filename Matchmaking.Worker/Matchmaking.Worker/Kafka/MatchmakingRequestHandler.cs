using Confluent.Kafka;
using Matchmaking.Worker.Data;
using System.Text.Json;
using System.Threading.Channels;

namespace Matchmaking.Worker.Kafka
{
    internal class MatchmakingRequestHandler : ITopicHandler
    {
        public string Topic { get; } = string.Empty;

        private readonly ChannelWriter<string> writer;

        public MatchmakingRequestHandler(string topic, ChannelWriter<string> writer)
        {
            this.Topic = topic;
            this.writer = writer;
        }

        public async Task HandleAsync(ConsumeResult<Ignore, string> message, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(message.Message.Value)) return;

            MatchMakingRequestData? req = null;
            try
            {
                req = JsonSerializer.Deserialize<MatchMakingRequestData>(message.Message.Value);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[RequestHandler] Bad JSON: {ex.Message}");
                return;
            }

            if (req is null || string.IsNullOrWhiteSpace(req.UserId)) return;

            if (!writer.TryWrite(req.UserId))
                await writer.WriteAsync(req.UserId, ct);
        }
    }
}
