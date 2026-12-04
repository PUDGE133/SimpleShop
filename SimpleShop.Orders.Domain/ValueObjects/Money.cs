namespace SimpleShop.Orders.Domain.ValueObjects;

// record дает нам неизменяемость (immutable) и сравнение по значению "из коробки"
public record Money
{
    public decimal Amount { get; }
    public string Currency { get; private set; } = null!;

    // Приватный конструктор для EF Core, если понадобится
    private Money() { }

    public Money(decimal amount, string currency)
    {
        if (amount < 0)
            throw new ArgumentException("Сумма не может быть отрицательной", nameof(amount));

        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Валюта обязательна", nameof(currency));

        Amount = amount;
        Currency = currency;
    }

    // Добавление денег (бизнес-логика)
    public Money Add(Money other)
    {
        if (Currency != other.Currency)
            throw new InvalidOperationException("Нельзя складывать разные валюты");

        return new Money(Amount + other.Amount, Currency);
    }
}