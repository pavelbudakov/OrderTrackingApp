using Microsoft.EntityFrameworkCore;
using OrderTracking.Core.Entities;
using OrderTracking.Core.Interfaces;
using OrderTracking.Infrastructure.Data;

namespace OrderTracking.Infrastructure.Repositories;

/// <summary>
/// Репозиторий для работы с заказами в базе данных
/// </summary>
public class OrderRepository : IOrderRepository
{
    private readonly OrderDbContext _context;

    public OrderRepository(OrderDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Получить все заказы
    /// </summary>
    public async Task<IEnumerable<Order>> GetAllAsync()
    {
        return await _context.Orders
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    /// <summary>
    /// Получить заказ по ID
    /// </summary>
    public async Task<Order?> GetByIdAsync(Guid id)
    {
        return await _context.Orders.FindAsync(id);
    }

    /// <summary>
    /// Создать новый заказ
    /// </summary>
    public async Task<Order> CreateAsync(Order order)
    {
        order.CreatedAt = DateTime.UtcNow;
        order.UpdatedAt = DateTime.UtcNow;
        
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        
        return order;
    }

    /// <summary>
    /// Обновить статус заказа
    /// </summary>
    public async Task<Order?> UpdateStatusAsync(Guid id, OrderStatus status)
    {
        var order = await _context.Orders.FindAsync(id);
        
        if (order == null)
            return null;
        
        order.Status = status;
        order.UpdatedAt = DateTime.UtcNow;
        
        await _context.SaveChangesAsync();
        
        return order;
    }
}