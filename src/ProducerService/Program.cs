using ProducerService;
using ProducerService.Abstractions;
using ProducerService.Configuration;
using ProducerService.Services;

var builder = Host.CreateApplicationBuilder(args);

// Configuración
builder.Services.Configure<KafkaSettings>(
    builder.Configuration.GetSection(KafkaSettings.SectionName));

// Servicios (Inyección de Dependencias)
builder.Services.AddSingleton<ICryptoPriceGenerator, CryptoPriceGenerator>();
builder.Services.AddSingleton<IKafkaProducerService, KafkaProducerService>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
