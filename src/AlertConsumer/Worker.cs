using AlertConsumer.Abstractions;
using AlertConsumer.Configuration;
using AlertConsumer.Models;
using Microsoft.Extensions.Options;

namespace AlertConsumer;

public sealed class Worker : BackgroundService
{
    private readonly IKafkaConsumerService _consumerService;
    private readonly IDeserializer<CryptoPrice> _deserializer;
    private readonly IAlertService _alertService;
    private readonly KafkaSettings _settings;
    private readonly ILogger<Worker> _logger;

    public Worker(
        IKafkaConsumerService consumerService,
        IDeserializer<CryptoPrice> deserializer,
        IAlertService alertService,
        IOptions<KafkaSettings> options,
        ILogger<Worker> logger)
    {
        _consumerService = consumerService;
        _deserializer = deserializer;
        _alertService = alertService;
        _settings = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("AlertConsumer started. Subscribing to topic: {Topic} with GroupId: {GroupId}",
            _settings.Topic, _settings.GroupId);

        _consumerService.Subscribe(_settings.Topic);

        await Task.Yield(); // Permite que el worker se registre antes de iniciar el loop bloqueante

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var result = _consumerService.Consume(stoppingToken);

                    if (result is null)
                    {
                        continue; // EOF o timeout
                    }

                    var price = _deserializer.Deserialize(result.Value);

                    _logger.LogDebug("Consumed: {Symbol} = ${Price} from {Exchange} [Topic: {Topic}, Partition: {Partition}, Offset: {Offset}]",
                        price.Symbol, price.Price, price.Exchange, result.Topic, result.Partition, result.Offset);

                    // Evaluar alertas
                    _alertService.EvaluateAndAlert(price);
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing message");
                }
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Consumption cancelled");
        }
        finally
        {
            _consumerService.Unsubscribe();
        }

        _logger.LogInformation("AlertConsumer stopping...");
    }
}
