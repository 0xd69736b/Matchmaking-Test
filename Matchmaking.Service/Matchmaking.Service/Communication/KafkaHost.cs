using Confluent.Kafka;
using Matchmaking.Service.Settings;
using System;

namespace Matchmaking.Service.Communication
{
    internal class KafkaHost : IDisposable
    {
        private readonly IProducer<Null, string> producer;
        private readonly KafkaSettings settings;

        public KafkaHost(KafkaSettings settings)
        {
            this.settings = settings;
            var producerConfig = new ProducerConfig
            {
                BootstrapServers = settings.BootstrapAddress,
                Acks = Enum.TryParse<Acks>(settings.Acks, out var acks) ? acks : Acks.All
            };

            producer = new ProducerBuilder<Null, string>(producerConfig).Build();
        }

        public IProducer<Null, string> Producer => producer;

        /// <summary>
        /// Create a Kafka consumer (Ignore key, string value).
        /// Subscribe to the topic yourself or use the returned consumer directly.
        /// </summary>
        public IConsumer<Ignore, string> CreateConsumer(KafkaConsumerSettings cfg)
        {
            var consumerConfig = new ConsumerConfig
            {
                BootstrapServers = settings.BootstrapAddress,
                GroupId = cfg.GroupId,
                EnableAutoCommit = cfg.EnableAutoCommit,
                AllowAutoCreateTopics = cfg.AllowAutoCreateTopics,
                AutoOffsetReset = Enum.TryParse<AutoOffsetReset>(cfg.AutoOffsetReset, true, out var reset)
                    ? reset
                    : AutoOffsetReset.Earliest
            };

            return new ConsumerBuilder<Ignore, string>(consumerConfig).Build();
        }

        public void Dispose()
        {
            producer.Flush(TimeSpan.FromSeconds(5));
            producer.Dispose();
        }
    }
}
