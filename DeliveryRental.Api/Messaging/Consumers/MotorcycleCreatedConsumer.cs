using System.Text;
using Application.DTOs.Messages;
using DeliveryRental.Domain.Entities;
using DeliveryRental.Infrastructure.Data;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace DeliveryRental.API.Messaging.Consumers
{
    public class MotorcycleCreatedConsumer : BackgroundService
    {
        private readonly ILogger<MotorcycleCreatedConsumer> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private IConnection? _connection;
        private IModel? _channel;

        public MotorcycleCreatedConsumer(
            ILogger<MotorcycleCreatedConsumer> logger,
            IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        private void InitializeRabbitMqListener()
        {
            var factory = new ConnectionFactory()
            {
                HostName = Environment.GetEnvironmentVariable("RABBITMQ_HOST") ?? "localhost",
                UserName = Environment.GetEnvironmentVariable("RABBITMQ_USER") ?? "guest",
                Password = Environment.GetEnvironmentVariable("RABBITMQ_PASS") ?? "guest",
                Port = int.TryParse(Environment.GetEnvironmentVariable("RABBITMQ_PORT"), out var port) ? port : 5672,
                DispatchConsumersAsync = true
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            _channel.QueueDeclare(
                queue: "motorcycle.created",
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            InitializeRabbitMqListener();

            var consumer = new AsyncEventingBasicConsumer(_channel);
            consumer.Received += async (sender, args) =>
            {
                var body = args.Body.ToArray();
                var json = Encoding.UTF8.GetString(body);

                try
                {
                    var message = JsonConvert.DeserializeObject<MotorcycleCreatedEvent>(json);

                    if (message != null && message.Year == 2024)
                    {
                        var notification = new MotorcycleNotification
                        {
                            Id = Guid.NewGuid(),
                            MotorcycleId = message.Id,
                            Identifier = message.Id.ToString(),
                            Year = message.Year,
                            Model = message.Model,
                            Plate = message.Plate,
                            ReceivedAt = DateTime.UtcNow
                        };

                        using var scope = _scopeFactory.CreateScope();
                        var dbContext = scope.ServiceProvider.GetRequiredService<DeliveryRentalDbContext>();

                        await dbContext.MotorcycleNotifications.AddAsync(notification, stoppingToken);
                        await dbContext.SaveChangesAsync(stoppingToken);
                    }

                    _channel.BasicAck(args.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erro ao processar mensagem RabbitMQ.");
                    _channel.BasicNack(args.DeliveryTag, false, true);
                }
            };

            _channel.BasicConsume(
                queue: "motorcycle.created",
                autoAck: false,
                consumer: consumer
            );

            return Task.CompletedTask;
        }

        public override void Dispose()
        {
            try
            {
                _channel?.Close();
                _connection?.Close();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao fechar conexão RabbitMQ.");
            }
            base.Dispose();
        }
    }
}
