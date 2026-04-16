using System.Text.Json;
using AlertConsumer.Abstractions;
using AlertConsumer.Models;

namespace AlertConsumer.Services;

public sealed class JsonPriceDeserializer : IDeserializer<CryptoPrice>
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public CryptoPrice Deserialize(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            throw new ArgumentException("JSON cannot be null or empty", nameof(json));
        }

        var result = JsonSerializer.Deserialize<CryptoPrice>(json, Options);
        
        if (result is null)
        {
            throw new JsonException("Failed to deserialize JSON to CryptoPrice");
        }

        return result;
    }
}
