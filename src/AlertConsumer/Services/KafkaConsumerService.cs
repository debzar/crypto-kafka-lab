using Confluent.Kafka;
using Microsoft.Extensions.Options;
using AlertConsumer.Abstractions;
using AlertConsumer.Configuration;

namespace AlertConsumer.Services;

public sealed class KafkaConsumerService : IKafkaConsumerService
{
    private readonly IConsumer<string, string> _consumer;
    private readonly ILogger<KafkaConsumerService> _logger;
    private bool _disposed;

    public KafkaConsumerService(
        IOptions<KafkaSettings> options,
        ILogger<KafkaConsumerService> logger)
    {
        var settings = options.Value;
        _logger = logger;

        var config = new ConsumerConfig
        {
            BootstrapServers = settings.BootstrapServers,
            GroupId = settings.GroupId,
            AutoOffsetReset = ParseAutoOffsetReset(settings.AutoOffsetReset),
            EnableAutoCommit = true,
            AutoCommitIntervalMs = 5000,
            EnablePartitionEof = true,
            SessionTimeoutMs = 10000,
            HeartbeatIntervalMs = 3000
        };

        _consumer = new ConsumerBuilder<string, string>(config)
            .SetErrorHandler((_, e) => _logger.LogError("Kafka error: {Reason}", e.Reason))
            .SetPartitionsAssignedHandler((_, partitions) =>
                _logger.LogInformation("Partitions assigned: {Partitions}",
                    string.Join(", ", partitions.Select(p => $"{p.Topic}:{p.Partition}"))))
            .SetPartitionsRevokedHandler((_, partitions) =>
                _logger.LogInformation("Partitions revoked: {Partitions}",
                    string.Join(", ", partitions.Select(p => $"{p.Topic}:{p.Partition}"))))
            .Build();

        _logger.LogInformation("Kafka consumer initialized. GroupId: {GroupId}, BootstrapServers: {BootstrapServers}",
            settings.GroupId, settings.BootstrapServers);
    }

    public void Subscribe(string topic)
    {
        ThrowIfDisposed();
        _consumer.Subscribe(topic);
        _logger.LogInformation("Subscribed to topic: {Topic}", topic);
    }

    public Abstractions.ConsumeResult<string, string>? Consume(CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        try
        {
            var result = _consumer.Consume(cancellationToken);

            if (result.IsPartitionEOF)
            {
                _logger.LogDebug("Reached end of partition {Partition} in topic {Topic}",
                    result.Partition, result.Topic);
                return null;
            }

            return new Abstractions.ConsumeResult<string, string>
            {
                Key = result.Message.Key,
                Value = result.Message.Value,
                Topic = result.Topic,
                Partition = result.Partition.Value,
                Offset = result.Offset.Value
            };
        }
        catch (ConsumeException ex)
        {
            _logger.LogError(ex, "Consume error: {Reason}", ex.Error.Reason);
            throw;
        }
    }

    public void Unsubscribe()
    {
        ThrowIfDisposed();
        _consumer.Unsubscribe();
        _logger.LogInformation("Unsubscribed from all topics");
    }

    public void Dispose()
    {
        if (_disposed) return;

        _consumer?.Close();
        _consumer?.Dispose();
        _disposed = true;

        _logger.LogInformation("Kafka consumer disposed");
    }

    private static AutoOffsetReset ParseAutoOffsetReset(string value)
    {
        return value?.ToLowerInvariant() switch
        {
            "latest" => AutoOffsetReset.Latest,
            _ => AutoOffsetReset.Earliest
        };
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(KafkaConsumerService));
        }
    }
}
