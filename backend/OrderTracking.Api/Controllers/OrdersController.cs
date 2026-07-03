using Microsoft.AspNetCore.Mvc;
using OrderTracking.Core.DTOs;
using OrderTracking.Core.Entities;
using OrderTracking.Core.Interfaces;
using OrderTracking.Api.Services;

namespace OrderTracking.Api.Controllers;

/// <summary>
/// Контроллер для управления заказами
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderRepository _orderRepository;
    private readonly IOrderEventService _eventService;
    private readonly SseConnectionManager _sseManager;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        IOrderRepository orderRepository,
        IOrderEventService eventService,
        SseConnectionManager sseManager,
        ILogger<OrdersController> logger)
    {
        _orderRepository = orderRepository;
        _eventService = eventService;
        _sseManager = sseManager;
        _logger = logger;
    }

    /// <summary>
    /// Получить список всех заказов
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
    {
        _logger.LogInformation("Запрос списка всех заказов");
        var orders = await _orderRepository.GetAllAsync();
        return Ok(orders);
    }

    /// <summary>
    /// Получить заказ по идентификатору
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Order>> GetOrder(Guid id)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        if (order == null) return NotFound();
        return Ok(order);
    }

    /// <summary>
    /// Создать новый заказ
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Order>> CreateOrder([FromBody] CreateOrderRequest request)
    {
        var order = new Order
        {
            Id = Guid.NewGuid(),
            OrderNumber = request.OrderNumber,
            Description = request.Description,
            Status = OrderStatus.Created,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var created = await _orderRepository.CreateAsync(order);
        await _eventService.PublishOrderEventAsync(created, "OrderCreated");
        
        _logger.LogInformation($"Создан новый заказ: {order.Id}");
        return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, created);
    }

    /// <summary>
    /// Обновить статус заказа
    /// </summary>
    [HttpPut("{id}/status")]
    public async Task<ActionResult<Order>> UpdateOrderStatus(Guid id, [FromBody] UpdateOrderStatusRequest request)
    {
        if (!Enum.TryParse<OrderStatus>(request.Status, true, out var newStatus))
            return BadRequest("Неверный статус");

        var order = await _orderRepository.UpdateStatusAsync(id, newStatus);
        if (order == null) return NotFound();

        await _eventService.PublishOrderEventAsync(order, "StatusChanged");
        await _sseManager.SendUpdateAsync(order.Id, order.Status.ToString(), order.UpdatedAt);
        
        _logger.LogInformation($"Статус заказа {order.Id} изменен на {newStatus}");
        return Ok(order);
    }

    /// <summary>
    /// Подписаться на обновления статуса заказа через SSE
    /// </summary>
    [HttpGet("{id}/stream")]
    public async Task StreamOrderStatus(Guid id)
    {
        Response.Headers.Append("Content-Type", "text/event-stream");
        Response.Headers.Append("Cache-Control", "no-cache");

        var writer = new StreamWriter(Response.Body);
        _sseManager.AddConnection(id, writer);

        try
        {
            // Отправляем начальное состояние
            var order = await _orderRepository.GetByIdAsync(id);
            if (order != null)
            {
                await writer.WriteAsync($"data: {{\"status\": \"{order.Status}\", \"updatedAt\": \"{order.UpdatedAt:O}\"}}\n\n");
                await writer.FlushAsync();
            }

            // Держим соединение открытым
            while (!HttpContext.RequestAborted.IsCancellationRequested)
            {
                await Task.Delay(1000);
            }
        }
        finally
        {
            _sseManager.RemoveConnection(id, writer);
        }
    }
}