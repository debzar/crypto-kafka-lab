using ProducerService.Models;

namespace ProducerService.Abstractions;

public interface ICryptoPriceGenerator
{
    CryptoPrice GenerateNextPrice();
}
