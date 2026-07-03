namespace OrderTracking.Core.Entities;

/// <summary>
/// Сущность заказа в системе отслеживания
/// </summary>
public class Order
{
    /// <summary>
    /// Уникальный идентификатор заказа
    /// </summary>
    public Guid Id { get; set; }
    
    /// <summary>
    /// Номер заказа для отображения пользователю
    /// </summary>
    public string OrderNumber { get; set; } = string.Empty;
    
    /// <summary>
    /// Описание заказа
    /// </summary>
    public string Description { get; set; } = string.Empty;
    
    /// <summary>
    /// Текущий статус заказа
    /// </summary>
    public OrderStatus Status { get; set; } = OrderStatus.Created;
    
    /// <summary>
    /// Дата и время создания заказа
    /// </summary>
    public DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// Дата и время последнего изменения
    /// </summary>
    public DateTime UpdatedAt { get; set; }
}

/// <summary>
/// Возможные статусы заказа
/// </summary>
public enum OrderStatus
{
    Created,
    Shipped,
    Delivered,
    Cancelled
}