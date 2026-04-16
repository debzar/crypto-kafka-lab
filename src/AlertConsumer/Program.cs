using AlertConsumer;
using AlertConsumer.Abstractions;
using AlertConsumer.Configuration;
using AlertConsumer.Models;
using AlertConsumer.Services;

var builder = Host.CreateApplicationBuilder(args);

// Configuración
builder.Services.Configure<KafkaSettings>(
    builder.Configuration.GetSection(KafkaSettings.SectionName));
builder.Services.Configure<AlertSettings>(
    builder.Configuration.GetSection(AlertSettings.SectionName));

// Servicios (Inyección de Dependencias)
builder.Services.AddSingleton<IDeserializer<CryptoPrice>, JsonPriceDeserializer>();
builder.Services.AddSingleton<IAlertService, AlertService>();
builder.Services.AddSingleton<IKafkaConsumerService, KafkaConsumerService>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
