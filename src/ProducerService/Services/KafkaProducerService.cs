using System.Text.Json;
using Confluent.Kafka;
using Microsoft.Extensions.Options;
using ProducerService.Abstractions;
using ProducerService.Configuration;
using ProducerService.Models;

namespace ProducerService.Services;

public sealed class KafkaProducerService : IKafkaProducerService
{
    private readonly IProducer<string, string> _producer;
    private readonly KafkaSettings _settings;
    private readonly ILogger<KafkaProducerService> _logger;
    private bool _disposed;

    public KafkaProducerService(
        IOptions<KafkaSettings> options,
        ILogger<KafkaProducerService> logger)
    {
        _settings = options.Value;
        _logger = logger;
        
        var config = new ProducerConfig
        {
            BootstrapServers = _settings.BootstrapServers,
            Acks = Acks.Leader,
            EnableIdempotence = true,
            CompressionType = CompressionType.Snappy
        };

        _producer = new ProducerBuilder<string, string>(config).Build();
        _logger.LogInformation("Kafka producer initialized. BootstrapServers: {BootstrapServers}", 
            _settings.BootstrapServers);
    }

    public async Task ProduceAsync(CryptoPrice price, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        var json = JsonSerializer.Serialize(price);
        var key = price.Symbol;

        try
        {
            var result = await _producer.ProduceAsync(
                _settings.Topic,
                new Message<string, string> 
                { 
                    Key = key, 
                    Value = json,
                    Timestamp = Timestamp.Default
                },
                cancellationToken);

            _logger.LogDebug("Produced message to {Topic} [Partition: {Partition} @ {Offset}] - {Symbol}: ${Price}",
                result.Topic, result.Partition, result.Offset, price.Symbol, price.Price);
        }
        catch (ProduceException<string, string> ex)
        {
            _logger.LogError(ex, "Failed to produce message for {Symbol}: {Reason}",
                price.Symbol, ex.Error.Reason);
            throw;
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        
        _producer?.Flush(TimeSpan.FromSeconds(10));
        _producer?.Dispose();
        _disposed = true;
        
        _logger.LogInformation("Kafka producer disposed");
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(KafkaProducerService));
        }
    }
}
