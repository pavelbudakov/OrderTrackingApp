using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using OrderTracking.Api.Controllers;
using OrderTracking.Api.Services;
using OrderTracking.Core.DTOs;
using OrderTracking.Core.Entities;
using OrderTracking.Core.Interfaces;
using Xunit;

namespace OrderTracking.Tests.Controllers;

/// <summary>
/// Unit-тесты для контроллера заказов
/// </summary>
public class OrdersControllerTests
{
    private readonly Mock<IOrderRepository> _mockRepo;
    private readonly Mock<IOrderEventService> _mockEventService;
    private readonly Mock<ILogger<OrdersController>> _mockLogger;
    private readonly SseConnectionManager _sseManager;
    private readonly OrdersController _controller;

    public OrdersControllerTests()
    {
        _mockRepo = new Mock<IOrderRepository>();
        _mockEventService = new Mock<IOrderEventService>();
        _mockLogger = new Mock<ILogger<OrdersController>>();
        _sseManager = new SseConnectionManager();
        
        _controller = new OrdersController(
            _mockRepo.Object,
            _mockEventService.Object,
            _sseManager,
            _mockLogger.Object
        );
    }

    /// <summary>
    /// Проверяет успешное получение списка заказов
    /// </summary>
    [Fact]
    public async Task GetOrders_ShouldReturnAllOrders()
    {
        // Arrange
        var orders = new List<Order>
        {
            new() { Id = Guid.NewGuid(), OrderNumber = "ORD-001", Status = OrderStatus.Created },
            new() { Id = Guid.NewGuid(), OrderNumber = "ORD-002", Status = OrderStatus.Shipped }
        };

        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(orders);

        // Act
        var result = await _controller.GetOrders();

        // Assert
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.Value.Should().BeEquivalentTo(orders);
    }

    /// <summary>
    /// Проверяет получение заказа по существующему ID
    /// </summary>
    [Fact]
    public async Task GetOrder_WithValidId_ShouldReturnOrder()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var order = new Order 
        { 
            Id = orderId, 
            OrderNumber = "ORD-001",
            Status = OrderStatus.Created 
        };

        _mockRepo.Setup(r => r.GetByIdAsync(orderId)).ReturnsAsync(order);

        // Act
        var result = await _controller.GetOrder(orderId);

        // Assert
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.Value.Should().BeEquivalentTo(order);
    }

    /// <summary>
    /// Проверяет возврат 404 для несуществующего заказа
    /// </summary>
    [Fact]
    public async Task GetOrder_WithInvalidId_ShouldReturnNotFound()
    {
        // Arrange
        _mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Order?)null);

        // Act
        var result = await _controller.GetOrder(Guid.NewGuid());

        // Assert
        result.Result.Should().BeOfType<NotFoundResult>();
    }

    /// <summary>
    /// Проверяет успешное создание заказа
    /// </summary>
    [Fact]
    public async Task CreateOrder_WithValidRequest_ShouldCreateOrder()
    {
        // Arrange
        var request = new CreateOrderRequest
        {
            OrderNumber = "ORD-003",
            Description = "New test order"
        };

        Order? capturedOrder = null;
        _mockRepo.Setup(r => r.CreateAsync(It.IsAny<Order>()))
            .Callback<Order>(o => capturedOrder = o)
            .ReturnsAsync((Order o) => o);

        // Act
        var result = await _controller.CreateOrder(request);

        // Assert
        var createdResult = result.Result as CreatedAtActionResult;
        createdResult.Should().NotBeNull();
        capturedOrder.Should().NotBeNull();
        capturedOrder!.OrderNumber.Should().Be("ORD-003");
        capturedOrder.Description.Should().Be("New test order");
        capturedOrder.Status.Should().Be(OrderStatus.Created);
        
        _mockEventService.Verify(e => e.PublishOrderEventAsync(
            It.IsAny<Order>(), 
            "OrderCreated"), 
            Times.Once);
    }

    /// <summary>
    /// Проверяет обновление статуса заказа
    /// </summary>
    [Fact]
    public async Task UpdateOrderStatus_WithValidStatus_ShouldUpdateStatus()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var order = new Order
        {
            Id = orderId,
            OrderNumber = "ORD-004",
            Status = OrderStatus.Created,
            UpdatedAt = DateTime.UtcNow
        };

        var updatedOrder = new Order
        {
            Id = orderId,
            OrderNumber = "ORD-004",
            Status = OrderStatus.Shipped,
            UpdatedAt = DateTime.UtcNow.AddMinutes(1)
        };

        _mockRepo.Setup(r => r.UpdateStatusAsync(orderId, OrderStatus.Shipped))
            .ReturnsAsync(updatedOrder);

        var request = new UpdateOrderStatusRequest { Status = "Shipped" };

        // Act
        var result = await _controller.UpdateOrderStatus(orderId, request);

        // Assert
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        var returnedOrder = okResult!.Value as Order;
        returnedOrder!.Status.Should().Be(OrderStatus.Shipped);
        
        _mockEventService.Verify(e => e.PublishOrderEventAsync(
            updatedOrder, 
            "StatusChanged"), 
            Times.Once);
    }

    /// <summary>
    /// Проверяет валидацию некорректного статуса
    /// </summary>
    [Fact]
    public async Task UpdateOrderStatus_WithInvalidStatus_ShouldReturnBadRequest()
    {
        // Arrange
        var request = new UpdateOrderStatusRequest { Status = "InvalidStatus" };

        // Act
        var result = await _controller.UpdateOrderStatus(Guid.NewGuid(), request);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    /// <summary>
    /// Проверяет, что события не публикуются при ошибке обновления
    /// </summary>
    [Fact]
    public async Task UpdateOrderStatus_WhenOrderNotFound_ShouldReturnNotFound()
    {
        // Arrange
        _mockRepo.Setup(r => r.UpdateStatusAsync(It.IsAny<Guid>(), It.IsAny<OrderStatus>()))
            .ReturnsAsync((Order?)null);

        var request = new UpdateOrderStatusRequest { Status = "Shipped" };

        // Act
        var result = await _controller.UpdateOrderStatus(Guid.NewGuid(), request);

        // Assert
        result.Result.Should().BeOfType<NotFoundResult>();
        _mockEventService.Verify(e => e.PublishOrderEventAsync(
            It.IsAny<Order>(), 
            It.IsAny<string>()), 
            Times.Never);
    }
}