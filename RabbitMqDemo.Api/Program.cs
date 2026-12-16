
using RabbitMqDemo.Api.Models;
using RabbitMqDemo.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<RabbitMqPublisher>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapPost("/api/inventory", async (
    InventoryMessage message,
    RabbitMqPublisher publisher,
    CancellationToken cancellationToken) =>
{
    await publisher.PublishAsync(
        message,
        cancellationToken);

    return Results.Ok(new
    {
        success = true,
        message = "Envanter mesajı RabbitMQ tarafından onaylandı."
    });
});

app.Run();
