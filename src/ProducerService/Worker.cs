using ProducerService.Abstractions;
using ProducerService.Configuration;
using Microsoft.Extensions.Options;

namespace ProducerService;

public sealed class Worker : BackgroundService
{
    private readonly IKafkaProducerService _producerService;
    private readonly ICryptoPriceGenerator _priceGenerator;
    private readonly KafkaSettings _settings;
    private readonly ILogger<Worker> _logger;

    public Worker(
        IKafkaProducerService producerService,
        ICryptoPriceGenerator priceGenerator,
        IOptions<KafkaSettings> options,
        ILogger<Worker> logger)
    {
        _producerService = producerService;
        _priceGenerator = priceGenerator;
        _settings = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("ProducerService started. Publishing to topic: {Topic}", _settings.Topic);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var price = _priceGenerator.GenerateNextPrice();
                await _producerService.ProduceAsync(price, stoppingToken);

                _logger.LogInformation("Produced: {Symbol} = ${Price} from {Exchange}",
                    price.Symbol, price.Price, price.Exchange);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error producing message");
            }

            await Task.Delay(_settings.MessageIntervalMs, stoppingToken);
        }

        _logger.LogInformation("ProducerService stopping...");
    }
}
