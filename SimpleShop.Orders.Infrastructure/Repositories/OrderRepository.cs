using Microsoft.EntityFrameworkCore;
using SimpleShop.Orders.Application.Abstractions;
using SimpleShop.Orders.Domain.Entities;
using SimpleShop.Orders.Infrastructure.Persistence;

namespace SimpleShop.Orders.Infrastructure.Repositories;

public class OrderRepository(OrdersDbContext context) : IOrderRepository
{
    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Orders
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
    }

    public async Task AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        await context.Orders.AddAsync(order, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}