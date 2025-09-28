namespace Matchmaking.Service.Settings
{
    internal class KafkaSettings
    {
        public string BootstrapAddress = "";
        public string RequestTopic = "";
        public string CompleteTopic = "";
        public string BaseUrl = "";
        public string Acks = "All";
    }
}
