
namespace Matchmaking.Worker.Settings
{
    internal class AppSettings
    {
        public int PlayersPerMatch = 3;
        public int InboxCapacity = 0;
        public KafkaSettings KafkaSettings { get; set; } = new KafkaSettings();
    }
}
