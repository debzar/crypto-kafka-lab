namespace ProducerService.Configuration;

public class KafkaSettings
{
    public const string SectionName = "Kafka";

    public required string BootstrapServers { get; init; }
    public required string Topic { get; init; }
    public int MessageIntervalMs { get; init; } = 1000;
}
