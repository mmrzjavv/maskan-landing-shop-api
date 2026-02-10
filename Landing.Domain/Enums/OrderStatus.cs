namespace Landing.Domain.Enums;

public enum OrderStatus
{
    PendingPayment = 0,
    Paid = 1,
    PendingTransfer = 2,
    Shipped = 3,
    Delivered = 4,
    Cancelled = 5
}
