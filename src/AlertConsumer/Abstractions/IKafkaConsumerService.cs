namespace AlertConsumer.Abstractions;

public interface IKafkaConsumerService : IDisposable
{
    void Subscribe(string topic);
    ConsumeResult<string, string>? Consume(CancellationToken cancellationToken = default);
    void Unsubscribe();
}

public record ConsumeResult<TKey, TValue>
{
    public required TKey Key { get; init; }
    public required TValue Value { get; init; }
    public required string Topic { get; init; }
    public required int Partition { get; init; }
    public required long Offset { get; init; }
}
