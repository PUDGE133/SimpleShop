namespace SimpleShop.Orders.Domain.Enums;

/// <summary>
/// Статус заказа
/// </summary>
public enum OrderStatus
{
    /// <summary>
    /// Черновик (создан)
    /// </summary>
    Draft = 1,

    /// <summary>
    /// Оплачен
    /// </summary>
    Paid = 2,

    /// <summary>
    /// Отправлен
    /// </summary>
    Shipped = 3,

    /// <summary>
    /// Отменен
    /// </summary>
    Cancelled = 4
}