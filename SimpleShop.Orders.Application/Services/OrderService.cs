using SimpleShop.Orders.Application.Abstractions;
using SimpleShop.Orders.Domain.Entities;

namespace SimpleShop.Orders.Application.Services;

// DTO для передачи данных из Web-слоя в Application
public record CreateOrderItemDto(Guid ProductId, string ProductName, decimal Price, string Currency, int Quantity);
public record CreateOrderDto(Guid UserId, List<CreateOrderItemDto> Items);

public class OrderService(IOrderRepository repository, IEventPublisher eventPublisher)
{
    public async Task<Guid> CreateOrderAsync(CreateOrderDto dto, CancellationToken cancellationToken = default)
    {
        // 1. Создаем доменный объект (бизнес-правила внутри)
        var order = Order.Create(dto.UserId);

        // 2. Добавляем товары
        foreach (var item in dto.Items)
        {
            order.AddItem(item.ProductId, item.ProductName, item.Price, item.Currency, item.Quantity);
        }

        // 3. Сохраняем через интерфейс (слой Application не знает, как именно сохраняется)
        await repository.AddAsync(order, cancellationToken);

        // 4. Публикуем событие для других микросервисов (Kafka)
        // Пока мы просто вызываем интерфейс, реализация будет позже.
        var orderCreatedEvent = new { OrderId = order.Id, order.UserId };
        await eventPublisher.PublishAsync(orderCreatedEvent, cancellationToken);

        return order.Id;
    }
}