using System.Collections.Concurrent;

namespace OrderTracking.Api.Services;

/// <summary>
/// Управляет подключениями Server-Sent Events для уведомлений о статусе заказов
/// </summary>
public class SseConnectionManager
{
    private readonly ConcurrentDictionary<Guid, List<StreamWriter>> _connections = new();

    /// <summary>
    /// Добавляет клиента для получения уведомлений о заказе
    /// </summary>
    public void AddConnection(Guid orderId, StreamWriter writer)
    {
        _connections.AddOrUpdate(orderId,
            _ => new List<StreamWriter> { writer },
            (_, list) =>
            {
                list.Add(writer);
                return list;
            });
    }

    /// <summary>
    /// Удаляет клиента из списка уведомлений
    /// </summary>
    public void RemoveConnection(Guid orderId, StreamWriter writer)
    {
        if (_connections.TryGetValue(orderId, out var writers))
        {
            writers.Remove(writer);
            if (writers.Count == 0)
                _connections.TryRemove(orderId, out _);
        }
    }

    /// <summary>
    /// Отправляет обновление статуса всем подключенным клиентам
    /// </summary>
    public async Task SendUpdateAsync(Guid orderId, string status, DateTime updatedAt)
    {
        if (_connections.TryGetValue(orderId, out var writers))
        {
            var data = $"data: {{\"status\": \"{status}\", \"updatedAt\": \"{updatedAt:O}\"}}\n\n";
            foreach (var writer in writers.ToList())
            {
                try
                {
                    await writer.WriteAsync(data);
                    await writer.FlushAsync();
                }
                catch
                {
                    RemoveConnection(orderId, writer);
                }
            }
        }
    }
}