using Domain.Exceptions;
using Stateless;

namespace Domain.Entities.Orders;

public sealed class OrderStateMachine
{
    private readonly StateMachine<OrderStatus, OrderStatusTrigger> _sm;

    public OrderStateMachine(Order order)
    {
        _sm = new StateMachine<OrderStatus, OrderStatusTrigger>(
            () => order.Status,
            order.SetStatus);

        Configure();
    }

    public bool CanFire(OrderStatusTrigger trigger) => _sm.CanFire(trigger);

    public IReadOnlyList<OrderStatusTrigger> PermittedTriggers
    {
        get
        {
            var triggers = Enum.GetValues<OrderStatusTrigger>();
            return triggers.Where(_sm.CanFire).ToList();
        }
    }

    public void Fire(OrderStatusTrigger trigger)
    {
        _sm.Fire(trigger);
    }

    private void Configure()
    {
        _sm.Configure(OrderStatus.InProgress)
            .Permit(OrderStatusTrigger.MarkReady, OrderStatus.ReadyForDelivery)
            .Permit(OrderStatusTrigger.Cancel, OrderStatus.RefundPending);

        _sm.Configure(OrderStatus.ReadyForDelivery)
            .Permit(OrderStatusTrigger.Deliver, OrderStatus.Delivered)
            .Permit(OrderStatusTrigger.Cancel, OrderStatus.RefundPending)
            .Permit(OrderStatusTrigger.Refund, OrderStatus.Refunded);

        _sm.Configure(OrderStatus.Delivered)
            .Permit(OrderStatusTrigger.Complete, OrderStatus.Completed)
            .Permit(OrderStatusTrigger.Cancel, OrderStatus.RefundPending)
            .Permit(OrderStatusTrigger.Refund, OrderStatus.Refunded);

        _sm.Configure(OrderStatus.Completed)
            .Permit(OrderStatusTrigger.Refund, OrderStatus.Refunded);

        _sm.Configure(OrderStatus.RefundPending)
            .Permit(OrderStatusTrigger.Refund, OrderStatus.Refunded);

        _sm.Configure(OrderStatus.Refunded);

        _sm.OnUnhandledTrigger((state, trigger) =>
            throw new StateTransitionException($"An order that is {state} can't be moved with {trigger}."));
    }
}
