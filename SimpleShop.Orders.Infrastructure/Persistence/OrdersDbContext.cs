using Microsoft.EntityFrameworkCore;
using SimpleShop.Orders.Domain.Entities;

namespace SimpleShop.Orders.Infrastructure.Persistence;

public class OrdersDbContext(DbContextOptions<OrdersDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Order>(builder =>
        {
            builder.HasKey(o => o.Id);
            builder.Property(o => o.Status).HasConversion<string>();

            // Указываем EF Core, что свойство Items нужно искать в приватном поле "_items"
            builder.Metadata.FindNavigation(nameof(Order.Items))!
                   .SetPropertyAccessMode(PropertyAccessMode.Field);

            // Настраиваем вложенную сущность OrderItem
            builder.OwnsMany(o => o.Items, itemBuilder =>
            {
                itemBuilder.ToTable("OrderItems");
                itemBuilder.WithOwner().HasForeignKey("OrderId");
                itemBuilder.HasKey(i => i.Id);

                // Настраиваем Value Object Money внутри OrderItem
                itemBuilder.OwnsOne(i => i.Price, priceBuilder =>
                {
                    priceBuilder.Property(p => p.Amount)
                        .HasColumnName("Price_Amount")
                        .HasPrecision(18, 2);

                    priceBuilder.Property(p => p.Currency)
                        .HasColumnName("Price_Currency")
                        .HasMaxLength(3);
                });
            });
        });
    }
}