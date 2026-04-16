namespace AlertConsumer.Configuration;

public class AlertSettings
{
    public const string SectionName = "Alerts";

    public Dictionary<string, decimal> PriceThresholds { get; init; } = new();
}
