using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using DeliveryRental.Domain.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata;
using RabbitChannel = RabbitMQ.Client.IModel;


public class RabbitMqMessageBus : IMessageBus, IDisposable
{
    private readonly IConnection _connection;
    private readonly RabbitChannel _channel;


    public RabbitMqMessageBus(IConfiguration configuration)
    {
        var factory = new ConnectionFactory
        {
            HostName = configuration["MessageBroker:Host"] ?? "localhost",
            Port = int.Parse(configuration["MessageBroker:Port"] ?? "5672"),
            UserName = configuration["MessageBroker:Username"] ?? "guest",
            Password = configuration["MessageBroker:Password"] ?? "guest",
            VirtualHost = configuration["MessageBroker:VirtualHost"] ?? "/"
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
    }

    public Task PublishAsync(string topic, object data)
    {
        _channel.QueueDeclare(
            queue: topic,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );

        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(data));

        _channel.BasicPublish(
            exchange: "",
            routingKey: topic,
            basicProperties: null,
            body: body);

        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _channel?.Close();
        _channel?.Dispose();
        _connection?.Close();
        _connection?.Dispose();
    }
}
