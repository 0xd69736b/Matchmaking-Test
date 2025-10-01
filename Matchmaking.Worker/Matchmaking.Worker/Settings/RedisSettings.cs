
namespace Matchmaking.Service.Settings
{
    internal class RedisSettings
    {
        public string Address = "localhost";
        public int Port = 6379;
        public string Parameters = "";
        public int Database = 0;
        public string KeyPrefix = "match";
    }
}
