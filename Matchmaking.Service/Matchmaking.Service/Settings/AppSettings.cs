namespace Matchmaking.Service.Settings
{

    internal class AppSettings
    {
        public int MinRequestPeriodMs = 100;
        public ServerSettings ServerSettings = new ServerSettings();
        public KafkaSettings KafkaSettings = new KafkaSettings();
        public KafkaConsumerSettings KafkaConsumerSettings = new KafkaConsumerSettings();
        public RedisSettings RedisSettings = new RedisSettings();
    }

}
