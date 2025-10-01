using Confluent.Kafka;
using System.Threading;
using System.Threading.Tasks;

namespace Matchmaking.Service.Kafka
{
    internal interface ITopicHandler
    {
        string Topic { get; }
        Task HandleAsync(ConsumeResult<Ignore, string> message, CancellationToken ct);
    }
}
