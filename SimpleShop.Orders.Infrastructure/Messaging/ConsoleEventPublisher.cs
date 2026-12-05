using Microsoft.Extensions.Logging;
using SimpleShop.Orders.Application.Abstractions;

namespace SimpleShop.Orders.Infrastructure.Messaging;

public class ConsoleEventPublisher(ILogger<ConsoleEventPublisher> logger) : IEventPublisher
{
    public Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default) where T : class
    {
        // В будущем здесь будет отправка в Kafka
        logger.LogInformation("Событие опубликовано: {EventName} {@Event}", typeof(T).Name, @event);
        return Task.CompletedTask;
    }
}