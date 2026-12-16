
using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace RabbitMqDemo.Worker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IConfiguration _configuration;

    public Worker(
        ILogger<Worker> logger,
        IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = _configuration["RabbitMQ:HostName"]!,
            Port = _configuration.GetValue<int>("RabbitMQ:Port"),
            UserName = _configuration["RabbitMQ:UserName"]!,
            Password = _configuration["RabbitMQ:Password"]!,
            VirtualHost = _configuration["RabbitMQ:VirtualHost"] ?? "/",
            AutomaticRecoveryEnabled = true
        };

        await using var connection =
            await factory.CreateConnectionAsync(
                cancellationToken: stoppingToken);

        await using var channel =
            await connection.CreateChannelAsync(
                cancellationToken: stoppingToken);

        var queueName =
            _configuration["RabbitMQ:QueueName"]!;

        await channel.QueueDeclareAsync(
            queue: queueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: stoppingToken
        );

        await channel.BasicQosAsync(
            prefetchSize: 0,
            prefetchCount: 1,
            global: false,
            cancellationToken: stoppingToken
        );

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (sender, eventArgs) =>
        {
            try
            {
                var json = Encoding.UTF8.GetString(
                    eventArgs.Body.Span);

                var inventory =
                    JsonSerializer.Deserialize<JsonElement>(json);

                _logger.LogInformation(
                    "Envanter mesajı alındı. MessageId: {MessageId}, Inventory: {Inventory}",
                    eventArgs.BasicProperties.MessageId,
                    inventory);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Mesaj işlenemedi. MessageId: {MessageId}",
                    eventArgs.BasicProperties.MessageId);

                await channel.BasicNackAsync(
                    deliveryTag: eventArgs.DeliveryTag,
                    multiple: false,
                    requeue: false
                );

                return;
            }

            await channel.BasicAckAsync(
                deliveryTag: eventArgs.DeliveryTag,
                multiple: false
            );

            _logger.LogInformation(
                "ACK gönderildi. MessageId: {MessageId}",
                eventArgs.BasicProperties.MessageId);
        };

        var consumerTag = await channel.BasicConsumeAsync(
            queue: queueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken
        );

        _logger.LogInformation(
            "RabbitMQ kuyruğu dinleniyor: {QueueName}",
            queueName);

        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
            when (stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Consumer durduruluyor.");
        }
        finally
        {
            if (channel.IsOpen)
                await channel.BasicCancelAsync(consumerTag);
        }
    }
}
