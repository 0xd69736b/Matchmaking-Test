using Matchmaking.Service.Settings;

namespace Matchmaking.Worker.Settings
{
    internal class AppSettings
    {
        public int PlayersPerMatch = 3;
        public ServerSettings ServerSettings { get; set; } = new ServerSettings();
        public KafkaSettings KafkaSettings { get; set; } = new KafkaSettings();
        public RedisSettings RedisSettings { get; set; } = new RedisSettings();
    }
}
