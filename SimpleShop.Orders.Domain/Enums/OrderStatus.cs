namespace SimpleShop.Orders.Domain.Enums;

public enum OrderStatus
{
    Draft = 1,     // Черновик (создан)
    Paid = 2,      // Оплачен
    Shipped = 3,   // Отправлен
    Cancelled = 4  // Отменен
}