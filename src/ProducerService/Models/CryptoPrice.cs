namespace ProducerService.Models;

public record CryptoPrice
{
    public required string Symbol { get; init; }
    public required decimal Price { get; init; }
    public required DateTimeOffset Timestamp { get; init; }
    public required string Exchange { get; init; }
}
