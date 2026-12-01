using Domain.Entities.Orders;
using Domain.Entities.Payments;
using Domain.Exceptions;
using Domain.Tests.Helpers;

namespace Domain.Tests.Entities.Payments;

public class PaymentTests
{
    private static Order CreateSavedOrder() => TestEntities.CreateOrder().WithId(57);

    [Fact]
    public void Create_MobileMoney_TakesOrderDetailsAndSucceeds()
    {
        var order = CreateSavedOrder();

        var payment = Payment.Create(order, PaymentMethod.MobileMoney, "MOMO-REF-123", MomoNetwork.MTN, "024 412 3456");

        Assert.Equal(PaymentStatus.Succeeded, payment.Status);
        Assert.Equal(57, payment.OrderId);
        Assert.Equal(order.CustomerId, payment.CustomerId);
        Assert.Equal(order.TotalPesewas, payment.AmountPesewas);
        Assert.Equal("MOMO-REF-123", payment.ProviderReference);
        Assert.Equal(MomoNetwork.MTN, payment.Network);
        Assert.Equal("233244123456", payment.PayerPhone);
    }

    [Fact]
    public void Create_Card_HasNoNetworkOrPhone()
    {
        var payment = Payment.Create(CreateSavedOrder(), PaymentMethod.Card, "CARD-REF-1");

        Assert.Equal(PaymentMethod.Card, payment.Method);
        Assert.Null(payment.Network);
        Assert.Null(payment.PayerPhone);
    }

    [Fact]
    public void Create_UnsavedOrder_Throws()
    {
        var order = TestEntities.CreateOrder();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Payment.Create(order, PaymentMethod.Card, "CARD-REF-1"));
    }

    [Fact]
    public void Create_MobileMoneyWithoutNetwork_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Payment.Create(CreateSavedOrder(), PaymentMethod.MobileMoney, "MOMO-REF-1", null, "0244123456"));
    }

    [Fact]
    public void Create_MobileMoneyWithoutPhone_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            Payment.Create(CreateSavedOrder(), PaymentMethod.MobileMoney, "MOMO-REF-1", MomoNetwork.Telecel));
    }

    [Fact]
    public void Create_CardWithNetwork_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            Payment.Create(CreateSavedOrder(), PaymentMethod.Card, "CARD-REF-1", MomoNetwork.MTN));
    }

    [Fact]
    public void Create_BlankProviderReference_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            Payment.Create(CreateSavedOrder(), PaymentMethod.Card, " "));
    }

    [Fact]
    public void MarkRefunded_Succeeded_BecomesRefunded()
    {
        var payment = Payment.Create(CreateSavedOrder(), PaymentMethod.Card, "CARD-REF-1");

        payment.MarkRefunded();

        Assert.Equal(PaymentStatus.Refunded, payment.Status);
    }

    [Fact]
    public void MarkRefunded_AlreadyRefunded_ThrowsStateTransitionException()
    {
        var payment = Payment.Create(CreateSavedOrder(), PaymentMethod.Card, "CARD-REF-1");
        payment.MarkRefunded();

        Assert.Throws<StateTransitionException>(() => payment.MarkRefunded());
    }
}
