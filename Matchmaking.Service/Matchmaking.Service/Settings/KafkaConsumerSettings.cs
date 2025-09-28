
namespace Matchmaking.Service.Settings
{
    internal class KafkaConsumerSettings
    {
        public string GroupId = "";
        public string Topic = "";
        public string AutoOffsetReset = "Earliest";
        public bool EnableAutoCommit = true;
        public bool AllowAutoCreateTopics = true;
    }
}
