using System.Text;
using System.Text.Json;
using OrderTracking.Core.Entities;
using OrderTracking.Core.Interfaces;
using RabbitMQ.Client;

namespace OrderTracking.Infrastructure.Services;

/// <summary>
/// Сервис для отправки событий о заказах в очередь сообщений RabbitMQ
/// </summary>
public class OrderEventService : IOrderEventService
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private const string ExchangeName = "order_events";

    /// <summary>
    /// Инициализирует соединение с RabbitMQ
    /// </summary>
    public OrderEventService(string hostname = "localhost")
    {
        var factory = new ConnectionFactory() { HostName = hostname };
        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
        _channel.ExchangeDeclare(ExchangeName, ExchangeType.Fanout, durable: true);
    }

    /// <summary>
    /// Публикует событие изменения заказа в очередь
    /// </summary>
    public async Task PublishOrderEventAsync(Order order, string eventType)
    {
        var eventMessage = new
        {
            OrderId = order.Id,
            OrderNumber = order.OrderNumber,
            Status = order.Status.ToString(),
            EventType = eventType,
            Timestamp = DateTime.UtcNow
        };

        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(eventMessage));
        
        _channel.BasicPublish(
            exchange: ExchangeName,
            routingKey: "",
            basicProperties: null,
            body: body);

        await Task.CompletedTask;
    }
}