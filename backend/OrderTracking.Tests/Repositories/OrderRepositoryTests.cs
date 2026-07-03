using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using OrderTracking.Core.Entities;
using OrderTracking.Infrastructure.Data;
using OrderTracking.Infrastructure.Repositories;
using Xunit;

namespace OrderTracking.Tests.Repositories;

/// <summary>
/// Unit-тесты для репозитория заказов
/// </summary>
public class OrderRepositoryTests : IDisposable
{
    private readonly OrderDbContext _context;
    private readonly OrderRepository _repository;

    public OrderRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<OrderDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new OrderDbContext(options);
        _repository = new OrderRepository(_context);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    /// <summary>
    /// Проверяет, что GetAllAsync возвращает все заказы
    /// </summary>
    [Fact]
    public async Task GetAllAsync_ShouldReturnAllOrders()
    {
        // Arrange
        var orders = new List<Order>
        {
            new() { Id = Guid.NewGuid(), OrderNumber = "ORD-001", Description = "Test 1", Status = OrderStatus.Created },
            new() { Id = Guid.NewGuid(), OrderNumber = "ORD-002", Description = "Test 2", Status = OrderStatus.Shipped }
        };

        await _context.Orders.AddRangeAsync(orders);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Should().BeEquivalentTo(orders);
    }

    /// <summary>
    /// Проверяет, что GetByIdAsync возвращает правильный заказ
    /// </summary>
    [Fact]
    public async Task GetByIdAsync_WithValidId_ShouldReturnOrder()
    {
        // Arrange
        var order = new Order 
        { 
            Id = Guid.NewGuid(), 
            OrderNumber = "ORD-001", 
            Description = "Test Order",
            Status = OrderStatus.Created,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _context.Orders.AddAsync(order);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(order.Id);

        // Assert
        result.Should().NotBeNull();
        result!.OrderNumber.Should().Be("ORD-001");
        result.Description.Should().Be("Test Order");
    }

    /// <summary>
    /// Проверяет, что GetByIdAsync возвращает null для несуществующего заказа
    /// </summary>
    [Fact]
    public async Task GetByIdAsync_WithInvalidId_ShouldReturnNull()
    {
        // Act
        var result = await _repository.GetByIdAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }

    /// <summary>
    /// Проверяет успешное создание заказа
    /// </summary>
    [Fact]
    public async Task CreateAsync_ShouldCreateOrder()
    {
        // Arrange
        var order = new Order
        {
            Id = Guid.NewGuid(),
            OrderNumber = "ORD-003",
            Description = "New Order",
            Status = OrderStatus.Created
        };

        // Act
        var result = await _repository.CreateAsync(order);

        // Assert
        result.Should().NotBeNull();
        result.OrderNumber.Should().Be("ORD-003");
        
        var savedOrder = await _context.Orders.FindAsync(order.Id);
        savedOrder.Should().NotBeNull();
    }

    /// <summary>
    /// Проверяет обновление статуса заказа
    /// </summary>
    [Fact]
    public async Task UpdateStatusAsync_ShouldUpdateOrderStatus()
    {
        // Arrange
        var order = new Order
        {
            Id = Guid.NewGuid(),
            OrderNumber = "ORD-004",
            Description = "Status Update Test",
            Status = OrderStatus.Created,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _context.Orders.AddAsync(order);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.UpdateStatusAsync(order.Id, OrderStatus.Shipped);

        // Assert
        result.Should().NotBeNull();
        result!.Status.Should().Be(OrderStatus.Shipped);
    }

    /// <summary>
    /// Проверяет, что обновление несуществующего заказа возвращает null
    /// </summary>
    [Fact]
    public async Task UpdateStatusAsync_WithInvalidId_ShouldReturnNull()
    {
        // Act
        var result = await _repository.UpdateStatusAsync(Guid.NewGuid(), OrderStatus.Shipped);

        // Assert
        result.Should().BeNull();
    }
}