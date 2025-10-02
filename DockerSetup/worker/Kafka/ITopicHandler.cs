using Confluent.Kafka;

namespace Matchmaking.Worker.Kafka
{
    internal interface ITopicHandler
    {
        string Topic { get; }
        Task HandleAsync(ConsumeResult<Ignore, string> message, CancellationToken ct);
    }
}
