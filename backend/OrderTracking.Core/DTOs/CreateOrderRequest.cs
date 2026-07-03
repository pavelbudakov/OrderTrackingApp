namespace OrderTracking.Core.DTOs;

/// <summary>
/// Модель запроса для создания нового заказа
/// </summary>
public class CreateOrderRequest
{
    /// <summary>
    /// Номер заказа
    /// </summary>
    public string OrderNumber { get; set; } = string.Empty;
    
    /// <summary>
    /// Описание заказа
    /// </summary>
    public string Description { get; set; } = string.Empty;
}

/// <summary>
/// Модель запроса для обновления статуса заказа
/// </summary>
public class UpdateOrderStatusRequest
{
    /// <summary>
    /// Новый статус заказа
    /// </summary>
    public string Status { get; set; } = string.Empty;
}