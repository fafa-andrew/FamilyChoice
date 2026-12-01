namespace Domain.Entities.Orders;

public enum OrderStatusTrigger
{
    MarkReady = 3,
    Deliver = 4,
    Complete = 5,
    Cancel = 6,
    Refund = 7
}
