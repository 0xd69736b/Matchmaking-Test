namespace Matchmaking.Service.Settings
{
    internal class KafkaSettings
    {
        public string BootstrapAddress = "";
        public string RequestTopic = "";
        public string CompleteTopic = "";
        public string GroupId = "";
        public string AutoOffsetReset = "Earliest";
        public bool EnableAutoCommit = true;
        public bool AllowAutoCreateTopics = true;
        public string Acks = "All";
    }
}
