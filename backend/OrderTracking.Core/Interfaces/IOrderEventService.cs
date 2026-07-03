using OrderTracking.Core.Entities;

namespace OrderTracking.Core.Interfaces;

/// <summary>
/// Интерфейс сервиса для отправки событий о заказах
/// </summary>
public interface IOrderEventService
{
    /// <summary>
    /// Публикует событие о заказе в очередь сообщений
    /// </summary>
    /// <param name="order">Заказ</param>
    /// <param name="eventType">Тип события (Created, Updated, StatusChanged и т.д.)</param>
    Task PublishOrderEventAsync(Order order, string eventType);
}