namespace AlertConsumer.Configuration;

public class KafkaSettings
{
    public const string SectionName = "Kafka";

    public required string BootstrapServers { get; init; }
    public required string Topic { get; init; }
    public required string GroupId { get; init; }
    public string AutoOffsetReset { get; init; } = "Earliest";
}
