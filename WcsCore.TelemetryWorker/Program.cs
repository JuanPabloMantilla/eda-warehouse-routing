using MassTransit;
using Microsoft.EntityFrameworkCore;
using WcsCore.TelemetryWorker.Consumers;
using WcsCore.TelemetryWorker.Data;

var builder = Host.CreateApplicationBuilder(args);

// Configure Entity Framework Core
var connectionString = builder.Configuration.GetConnectionString("TelemetryDb")
    ?? "Server=(localdb)\\MSSQLLocalDB;Database=WcsTelemetryDb;Trusted_Connection=True;TrustServerCertificate=True;";

builder.Services.AddDbContext<TelemetryDbContext>(options =>
    options.UseSqlServer(connectionString));

var rabbitHost = builder.Configuration["RabbitMQ:Host"] ?? "localhost";

// Configure MassTransit consumers and endpoints
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<ScanDetectedTelemetryConsumer>();
    x.AddConsumer<DivertBoxTelemetryConsumer>();
    x.AddConsumer<BoxRegisteredTelemetryConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(rabbitHost, "/", h => {
            h.Username("guest");
            h.Password("guest");
        });

        cfg.ReceiveEndpoint("telemetry.scans", e =>
        {
            e.ConfigureConsumer<ScanDetectedTelemetryConsumer>(context);
        });

        cfg.ReceiveEndpoint("telemetry.commands", e =>
        {
            e.ConfigureConsumer<DivertBoxTelemetryConsumer>(context);
        });

        cfg.ReceiveEndpoint("telemetry.registrations", e =>
        {
            e.ConfigureConsumer<BoxRegisteredTelemetryConsumer>(context);
        });
    });
});

var host = builder.Build();

// Apply pending EF Core migrations automatically on startup
using (var scope = host.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TelemetryDbContext>();
    db.Database.Migrate();
}

host.Run();