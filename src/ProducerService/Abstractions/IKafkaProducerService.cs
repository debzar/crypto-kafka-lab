using ProducerService.Models;

namespace ProducerService.Abstractions;

public interface IKafkaProducerService : IDisposable
{
    Task ProduceAsync(CryptoPrice price, CancellationToken cancellationToken = default);
}
