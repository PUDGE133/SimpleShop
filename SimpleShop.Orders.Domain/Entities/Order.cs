using SimpleShop.Orders.Domain.Enums;
using SimpleShop.Orders.Domain.ValueObjects;

namespace SimpleShop.Orders.Domain.Entities;

public class Order
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // Скрытая коллекция
    private readonly List<OrderItem> _items = [];

    // Отдаем наружу только для чтения, чтобы нельзя было добавить товар "в обход" бизнес-правил
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    // Для EF Core
    private Order() { }

    // Фабричный метод вместо публичного конструктора
    public static Order Create(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("Пользователь обязателен", nameof(userId));

        return new Order
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Status = OrderStatus.Draft,
            CreatedAt = DateTime.UtcNow
        };
    }

    // Бизнес-метод добавления товара
    public void AddItem(Guid productId, string productName, decimal priceAmount, string currency, int quantity)
    {
        if (Status != OrderStatus.Draft)
            throw new InvalidOperationException("Нельзя менять заказ, который уже оплачен или отменен");

        // Проверяем, есть ли уже такой товар
        var existingItem = _items.FirstOrDefault(x => x.ProductId == productId);

        if (existingItem != null)
        {
            existingItem.UpdateQuantity(existingItem.Quantity + quantity);
        }
        else
        {
            var money = new Money(priceAmount, currency);
            _items.Add(new OrderItem(productId, productName, money, quantity));
        }
    }

    // Изменение статуса
    public void MarkAsPaid()
    {
        if (_items.Count == 0)
            throw new InvalidOperationException("Нельзя оплатить пустой заказ");
        if (Status != OrderStatus.Draft)
            throw new InvalidOperationException("Оплатить можно только черновик");

        Status = OrderStatus.Paid;
    }
}