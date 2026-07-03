using OrderTracking.Core.Entities;

namespace OrderTracking.Core.Interfaces;

/// <summary>
/// Интерфейс репозитория для работы с заказами
/// </summary>
public interface IOrderRepository
{
    /// <summary>
    /// Получить все заказы
    /// </summary>
    Task<IEnumerable<Order>> GetAllAsync();
    
    /// <summary>
    /// Получить заказ по идентификатору
    /// </summary>
    Task<Order?> GetByIdAsync(Guid id);
    
    /// <summary>
    /// Создать новый заказ
    /// </summary>
    Task<Order> CreateAsync(Order order);
    
    /// <summary>
    /// Обновить статус заказа
    /// </summary>
    Task<Order?> UpdateStatusAsync(Guid id, OrderStatus status);
}