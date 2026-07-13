using MassTransit;
using WcsCore.RoutingEngine.Consumers;
using WcsCore.RoutingEngine.Services;
using WcsCore.RoutingEngine.IServices;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<IBoxTracker, BoxTracker>();
builder.Services.AddSingleton<ITopologyMap, TopologyMap>();

var rabbitHost = builder.Configuration["RabbitMQ:Host"] ?? "localhost";

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<ScanDetectedConsumer>();
    x.AddConsumer<BoxRegisteredConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(rabbitHost, "/", h => {
            h.Username("guest");
            h.Password("guest");
        });

        cfg.ReceiveEndpoint("routing.scans", e =>
        {
            e.ConfigureConsumer<ScanDetectedConsumer>(context);
        });

        cfg.ReceiveEndpoint("routing.box_registrations", e =>
        {
            e.ConfigureConsumer<BoxRegisteredConsumer>(context);
        });
    });
});

var host = builder.Build();
host.Run();