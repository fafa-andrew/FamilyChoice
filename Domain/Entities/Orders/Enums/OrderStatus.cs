namespace Domain.Entities.Orders;

public enum OrderStatus
{
    InProgress = 2, 
    ReadyForDelivery = 3,
    Delivered = 4,
    Completed = 5, 
    RefundPending = 7,
    Refunded = 8
}