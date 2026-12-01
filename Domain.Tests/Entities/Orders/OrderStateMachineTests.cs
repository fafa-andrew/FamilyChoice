using Domain.Entities.Orders;
using Domain.Exceptions;
using Domain.Tests.Helpers;

namespace Domain.Tests.Entities.Orders;

public class OrderStateMachineTests
{
    [Theory]
    [InlineData(new[] { OrderStatusTrigger.MarkReady }, OrderStatus.ReadyForDelivery)]
    [InlineData(new[] { OrderStatusTrigger.MarkReady, OrderStatusTrigger.Deliver }, OrderStatus.Delivered)]
    [InlineData(new[] { OrderStatusTrigger.MarkReady, OrderStatusTrigger.Deliver, OrderStatusTrigger.Complete }, OrderStatus.Completed)]
    [InlineData(new[] { OrderStatusTrigger.Cancel }, OrderStatus.RefundPending)]
    [InlineData(new[] { OrderStatusTrigger.Cancel, OrderStatusTrigger.Refund }, OrderStatus.Refunded)]
    [InlineData(new[] { OrderStatusTrigger.MarkReady, OrderStatusTrigger.Cancel }, OrderStatus.RefundPending)]
    [InlineData(new[] { OrderStatusTrigger.MarkReady, OrderStatusTrigger.Refund }, OrderStatus.Refunded)]
    [InlineData(new[] { OrderStatusTrigger.MarkReady, OrderStatusTrigger.Deliver, OrderStatusTrigger.Cancel }, OrderStatus.RefundPending)]
    [InlineData(new[] { OrderStatusTrigger.MarkReady, OrderStatusTrigger.Deliver, OrderStatusTrigger.Refund }, OrderStatus.Refunded)]
    [InlineData(new[] { OrderStatusTrigger.MarkReady, OrderStatusTrigger.Deliver, OrderStatusTrigger.Complete, OrderStatusTrigger.Refund }, OrderStatus.Refunded)]
    public void Fire_AllowedTriggers_ReachesExpectedStatus(OrderStatusTrigger[] triggers, OrderStatus expected)
    {
        var order = TestEntities.CreateOrder();
        var stateMachine = new OrderStateMachine(order);

        foreach (var trigger in triggers)
            stateMachine.Fire(trigger);

        Assert.Equal(expected, order.Status);
    }

    [Theory]
    [InlineData(new OrderStatusTrigger[0], OrderStatusTrigger.Deliver)]
    [InlineData(new OrderStatusTrigger[0], OrderStatusTrigger.Complete)]
    [InlineData(new OrderStatusTrigger[0], OrderStatusTrigger.Refund)]
    [InlineData(new[] { OrderStatusTrigger.MarkReady }, OrderStatusTrigger.Complete)]
    [InlineData(new[] { OrderStatusTrigger.MarkReady, OrderStatusTrigger.Deliver, OrderStatusTrigger.Complete }, OrderStatusTrigger.Cancel)]
    [InlineData(new[] { OrderStatusTrigger.Cancel }, OrderStatusTrigger.MarkReady)]
    [InlineData(new[] { OrderStatusTrigger.Cancel, OrderStatusTrigger.Refund }, OrderStatusTrigger.Refund)]
    [InlineData(new[] { OrderStatusTrigger.Cancel, OrderStatusTrigger.Refund }, OrderStatusTrigger.Cancel)]
    public void Fire_DisallowedTrigger_ThrowsAndKeepsStatus(OrderStatusTrigger[] setup, OrderStatusTrigger trigger)
    {
        var order = TestEntities.CreateOrder();
        var stateMachine = new OrderStateMachine(order);
        foreach (var step in setup)
            stateMachine.Fire(step);
        var statusBefore = order.Status;

        Assert.Throws<StateTransitionException>(() => stateMachine.Fire(trigger));
        Assert.Equal(statusBefore, order.Status);
    }

    [Fact]
    public void CanFire_InProgress_AllowsOnlyMarkReadyAndCancel()
    {
        var order = TestEntities.CreateOrder();
        var stateMachine = new OrderStateMachine(order);

        Assert.True(stateMachine.CanFire(OrderStatusTrigger.MarkReady));
        Assert.True(stateMachine.CanFire(OrderStatusTrigger.Cancel));
        Assert.False(stateMachine.CanFire(OrderStatusTrigger.Deliver));
        Assert.False(stateMachine.CanFire(OrderStatusTrigger.Complete));
        Assert.False(stateMachine.CanFire(OrderStatusTrigger.Refund));
    }
}
