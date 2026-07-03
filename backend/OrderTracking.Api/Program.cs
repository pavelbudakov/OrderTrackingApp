using Microsoft.EntityFrameworkCore;
using OrderTracking.Api.Services;
using OrderTracking.Core.Interfaces;
using OrderTracking.Infrastructure.Data;
using OrderTracking.Infrastructure.Repositories;
using OrderTracking.Infrastructure.Services;
using RabbitMQ.Client;

var builder = WebApplication.CreateBuilder(args);

// Явно указываем URL
builder.WebHost.UseUrls("http://localhost:5000");

// Добавление контроллеров
builder.Services.AddControllers();

// Настройка Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Order Tracking API", Version = "v1" });
});

// Настройка CORS для фронтенда
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Настройка Entity Framework Core с PostgreSQL
builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Регистрация репозиториев
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// Регистрация RabbitMQ
builder.Services.AddSingleton<IConnectionFactory>(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var hostname = configuration.GetValue<string>("RabbitMQ:Hostname") ?? "localhost";
    var username = configuration.GetValue<string>("RabbitMQ:Username") ?? "guest";
    var password = configuration.GetValue<string>("RabbitMQ:Password") ?? "guest";

    return new ConnectionFactory
    {
        HostName = hostname,
        UserName = username,
        Password = password,
        AutomaticRecoveryEnabled = true
    };
});

builder.Services.AddSingleton<IOrderEventService>(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var hostname = configuration.GetValue<string>("RabbitMQ:Hostname") ?? "localhost";
    return new OrderEventService(hostname);
});

builder.Services.AddSingleton<SseConnectionManager>();

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

// Создание базы данных и таблиц при запуске
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        logger.LogInformation("Попытка создания базы данных...");

        // Убеждаемся, что база данных создана
        bool created = await dbContext.Database.EnsureCreatedAsync();

        if (created)
        {
            logger.LogInformation("База данных успешно создана");
        }
        else
        {
            logger.LogInformation("Не удалось создать базу");
        }

        // Проверяем, что таблица Orders существует
        var canConnect = await dbContext.Database.CanConnectAsync();
        logger.LogInformation($"Подключение к БД: {canConnect}");

        // Проверяем количество заказов
        var orderCount = await dbContext.Orders.CountAsync();
        logger.LogInformation($"Количество заказов в БД: {orderCount}");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Ошибка при создании базы данных");

        // Повторная попытка через 5 секунд
        logger.LogInformation("Повторная попытка через 5 секунд...");
        await Task.Delay(5000);

        try
        {
            bool created = await dbContext.Database.EnsureCreatedAsync();
            if (created)
            {
                logger.LogInformation("База данных создана со второй попытки");
            }
            else
            {
                throw new Exception("Не удалось создать базу");
            }
        }
        catch (Exception retryEx)
        {
            logger.LogError(retryEx, "Не удалось создать базу данных");
        }
    }
}

// Настройка middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");
app.UseRouting();
app.MapControllers();

app.Logger.LogInformation("Order Tracking API запущен");
app.Run();