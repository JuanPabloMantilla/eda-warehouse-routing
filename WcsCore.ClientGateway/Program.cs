using MassTransit;
using Microsoft.AspNetCore.Mvc;
using WcsCore.Messages;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var rabbitHost = builder.Configuration["RabbitMQ:Host"] ?? "localhost";

// Configure MassTransit for publishing events
builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(rabbitHost, "/", h => {
            h.Username("guest");
            h.Password("guest");
        });
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// High-throughput ingestion endpoint
app.MapPost("/api/boxes/register", async (
    [FromBody] RegisterBoxRequest request,
    IPublishEndpoint publishEndpoint,
    ILogger<Program> logger) =>
{
    if (string.IsNullOrWhiteSpace(request.Barcode) || string.IsNullOrWhiteSpace(request.TargetScannerId))
    {
        logger.LogWarning("External registration attempt with invalid data. Barcode: {Barcode}", request.Barcode);
        return Results.BadRequest("Barcode and TargetScannerId are required parameters.");
    }

    var eventMsg = new BoxRegistered
    {
        EventId = Guid.NewGuid(),
        Barcode = request.Barcode,
        TargetScannerId = request.TargetScannerId,
        Timestamp = DateTimeOffset.UtcNow
    };

    await publishEndpoint.Publish(eventMsg);

    logger.LogInformation("Box {Barcode} registered with destination {TargetScannerId}. Event published.",
        request.Barcode, request.TargetScannerId);

    return Results.Accepted(value: new
    {
        Message = "Registration accepted and routed to the event bus.",
        eventMsg.EventId
    });
});

app.Run();

public record RegisterBoxRequest(string Barcode, string TargetScannerId);