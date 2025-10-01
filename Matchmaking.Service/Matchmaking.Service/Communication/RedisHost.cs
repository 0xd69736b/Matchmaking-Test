using Matchmaking.Service.Settings;
using StackExchange.Redis;
using System;

namespace Matchmaking.Service.Communication
{
    internal class RedisHost : IDisposable
    {

        private readonly ConnectionMultiplexer _mux;
        public IDatabase Db { get; }
        public string Prefix { get; }

        public RedisHost(RedisSettings settings)
        {
            string connectionAddress = $"{settings.Address}:{settings.Port},{settings.Parameters}";

            _mux = ConnectionMultiplexer.Connect(connectionAddress);
            Db = _mux.GetDatabase(settings.Database);
            Prefix = settings.KeyPrefix;
        }

        public void Dispose()
        {
            _mux.Dispose();
        }
    }
}
