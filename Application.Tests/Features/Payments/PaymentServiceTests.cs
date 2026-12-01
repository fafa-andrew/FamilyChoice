using Application.Abstractions.Data;
using Application.Abstractions.Data.Repositories;
using Application.Features.Payments;
using Application.Tests.Helpers;
using AwesomeAssertions;
using Domain.Entities.Orders;
using Domain.Entities.Payments;
using Domain.Exceptions;
using Moq;

namespace Application.Tests.Features.Payments;

public class PaymentServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    private PaymentService CreateSut(Mock<IBaseRepository<Payment>> repository) =>
        new(repository.Object, _unitOfWork.Object, TestMapper.Create());

    private static Payment CreatePayment(Order order, int id = 90)
    {
        var payment = Payment.Create(order, PaymentMethod.MobileMoney, "MOMO-REF-123", MomoNetwork.MTN, "0244123456").WithId(id);

        var orderProperty = typeof(Payment).GetProperty(nameof(Payment.Order));
        orderProperty!.SetValue(payment, order);

        return payment;
    }

    private static Order OrderIn(params OrderStatusTrigger[] triggers)
    {
        var order = TestEntities.CreateOrder(id: 57);
        var stateMachine = new OrderStateMachine(order);
        foreach (var trigger in triggers)
            stateMachine.Fire(trigger);

        return order;
    }

    [Theory]
    [InlineData(new[] { OrderStatusTrigger.MarkReady })]
    [InlineData(new[] { OrderStatusTrigger.MarkReady, OrderStatusTrigger.Deliver })]
    [InlineData(new[] { OrderStatusTrigger.MarkReady, OrderStatusTrigger.Deliver, OrderStatusTrigger.Complete })]
    [InlineData(new[] { OrderStatusTrigger.Cancel })]
    public async Task MarkRefundedAsync_RefundableOrder_RefundsPaymentAndOrder(OrderStatusTrigger[] triggers)
    {
        var order = OrderIn(triggers);
        var payment = CreatePayment(order);

        await CreateSut(RepositoryMocks.For(payment)).MarkRefundedAsync(90);

        payment.Status.Should().Be(PaymentStatus.Refunded);
        order.Status.Should().Be(OrderStatus.Refunded);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task MarkRefundedAsync_OrderStillInProgress_ThrowsAndDoesNotSave()
    {
        var order = OrderIn();
        var payment = CreatePayment(order);

        var act = () => CreateSut(RepositoryMocks.For(payment)).MarkRefundedAsync(90);

        await act.Should().ThrowAsync<StateTransitionException>();
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task MarkRefundedAsync_AlreadyRefunded_ThrowsStateTransitionException()
    {
        var order = OrderIn(OrderStatusTrigger.Cancel);
        var payment = CreatePayment(order);
        var sut = CreateSut(RepositoryMocks.For(payment));
        await sut.MarkRefundedAsync(90);

        var act = () => sut.MarkRefundedAsync(90);

        await act.Should().ThrowAsync<StateTransitionException>();
    }
}
