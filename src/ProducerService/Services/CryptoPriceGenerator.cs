using ProducerService.Abstractions;
using ProducerService.Models;

namespace ProducerService.Services;

public sealed class CryptoPriceGenerator : ICryptoPriceGenerator
{
    private readonly Random _random = new();
    private readonly string[] _symbols = { "BTC", "ETH", "SOL", "ADA", "DOT" };
    private readonly string[] _exchanges = { "Binance", "Coinbase", "Kraken", "Bitfinex" };

    private readonly Dictionary<string, decimal> _basePrices = new()
    {
        ["BTC"] = 65000m,
        ["ETH"] = 3500m,
        ["SOL"] = 150m,
        ["ADA"] = 0.45m,
        ["DOT"] = 7.20m
    };

    public CryptoPrice GenerateNextPrice()
    {
        var symbol = _symbols[_random.Next(_symbols.Length)];
        var basePrice = _basePrices[symbol];
        
        // Simular fluctuación de precio entre -5% y +5%
        var fluctuation = (decimal)(_random.NextDouble() * 0.1 - 0.05);
        var price = basePrice * (1 + fluctuation);

        // Para BTC, a veces generar precio bajo para probar alertas (< 61000)
        if (symbol == "BTC" && _random.Next(100) < 30)
        {
            price = _random.Next(58000, 60500);
        }

        return new CryptoPrice
        {
            Symbol = symbol,
            Price = Math.Round(price, 2),
            Timestamp = DateTimeOffset.UtcNow,
            Exchange = _exchanges[_random.Next(_exchanges.Length)]
        };
    }
}
