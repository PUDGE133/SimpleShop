using SimpleShop.Orders.Domain.ValueObjects;

namespace SimpleShop.Orders.Domain.Entities;

public class OrderItem
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; } = null!;
    public Money Price { get; private set; } = null!;
    public int Quantity { get; private set; }

    // Для EF Core
    private OrderItem() { }

    internal OrderItem(Guid productId, string productName, Money price, int quantity)
    {
        Id = Guid.NewGuid();
        ProductId = productId;
        ProductName = productName;
        Price = price;
        Quantity = quantity;
    }

    // Вычисляемая логика
    public Money GetTotalPrice() => new(Price.Amount * Quantity, Price.Currency);

    // Изменение количества (бизнес-правило)
    public void UpdateQuantity(int newQuantity)
    {
        if (newQuantity <= 0)
            throw new ArgumentException("Количество должно быть больше нуля");

        Quantity = newQuantity;
    }
}