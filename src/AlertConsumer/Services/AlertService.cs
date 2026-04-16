using System.Text;
using AlertConsumer.Abstractions;
using AlertConsumer.Configuration;
using AlertConsumer.Models;
using Microsoft.Extensions.Options;

namespace AlertConsumer.Services;

public sealed class AlertService : IAlertService
{
    private readonly AlertSettings _settings;
    private readonly ILogger<AlertService> _logger;

    public AlertService(
        IOptions<AlertSettings> options,
        ILogger<AlertService> logger)
    {
        _settings = options.Value;
        _logger = logger;
    }

    public void EvaluateAndAlert(CryptoPrice price)
    {
        if (!_settings.PriceThresholds.TryGetValue(price.Symbol, out var threshold))
        {
            return; // No hay umbral configurado para este símbolo
        }

        if (price.Price < threshold)
        {
            var alertMessage = BuildAlertMessage(price, threshold);
            LogAlert(alertMessage, price.Symbol, price.Price, threshold);
        }
    }

    private static string BuildAlertMessage(CryptoPrice price, decimal threshold)
    {
        var sb = new StringBuilder();
        sb.AppendLine();
        sb.AppendLine("╔═══════════════════════════════════════════════════════════════╗");
        sb.AppendLine("║                    ⚠️  ALERTA DE PRECIO  ⚠️                    ║");
        sb.AppendLine("╠═══════════════════════════════════════════════════════════════╣");
        sb.AppendLine($"║  Criptomoneda: {price.Symbol,-10}                                   ║");
        sb.AppendLine($"║  Precio Actual: ${price.Price:N2}                                ║");
        sb.AppendLine($"║  Umbral Configurado: ${threshold:N2}                             ║");
        sb.AppendLine($"║  Diferencia: ${threshold - price.Price:N2} ({((price.Price / threshold) - 1) * 100:F2}%)              ║");
        sb.AppendLine($"║  Exchange: {price.Exchange,-15}                         ║");
        sb.AppendLine($"║  Timestamp: {price.Timestamp:yyyy-MM-dd HH:mm:ss.fff}                    ║");
        sb.AppendLine("╚═══════════════════════════════════════════════════════════════╝");
        return sb.ToString();
    }

    private void LogAlert(string message, string symbol, decimal price, decimal threshold)
    {
        // Usar log level Warning para destacar la alerta en la consola
        _logger.LogWarning("🚨 ALERTA BTC: Precio {Symbol}=${Price:N2} cae por debajo del umbral de ${Threshold:N2}{Message}",
            symbol, price, threshold, message);
    }
}
