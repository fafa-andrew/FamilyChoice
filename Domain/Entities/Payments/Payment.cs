using Domain.Entities.Customers;
using Domain.Entities.Orders;
using Domain.Exceptions;
using Domain.Shared;

namespace Domain.Entities.Payments;

public sealed class Payment : OwnedBaseEntity
{
    private Payment() { }

    public int OrderId { get; private set; }
    public PaymentMethod Method { get; private set; }
    public MomoNetwork? Network { get; private set; }
    public string? PayerPhone { get; private set; }
    public long AmountPesewas { get; private set; }
    public string? ProviderReference { get; private set; }
    public PaymentStatus Status { get; private set; }

    public Customer Customer { get; private set; } = null!;
    public Order Order { get; private set; } = null!;

    public static Payment Create(
        Order order,
        PaymentMethod method,
        string providerReference,
        MomoNetwork? network = null,
        string? payerPhone = null)
    {
        Guard.AgainstNull(order, nameof(order));

        var payment = new Payment();

        payment.SetCustomerId(order.CustomerId);
        payment.SetOrderId(order.Id);
        payment.SetMethod(method, network, payerPhone);
        payment.SetAmount(order.TotalPesewas);
        payment.SetProviderReference(providerReference);
        payment.SetStatus(PaymentStatus.Succeeded);

        return payment;
    }

    public void MarkRefunded()
    {
        var stateMachine = new PaymentStateMachine(this);
        stateMachine.Fire(PaymentStatusTrigger.Refund);
    }

    internal void SetStatus(PaymentStatus status)
    {
        if (!Enum.IsDefined(status)) throw new ArgumentOutOfRangeException(nameof(status));
        Status = status;
    }

    private void SetOrderId(int orderId)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(orderId);
        OrderId = orderId;
    }

    private void SetMethod(PaymentMethod method, MomoNetwork? network, string? payerPhone)
    {
        if (!Enum.IsDefined(method)) throw new ArgumentOutOfRangeException(nameof(method));

        if (method == PaymentMethod.MobileMoney)
        {
            if (network is null || !Enum.IsDefined(network.Value))
                throw new ArgumentOutOfRangeException(nameof(network), "Mobile money payments require a network.");

            Method = method;
            Network = network;
            PayerPhone = Guard.AgainstBadPhone(
                payerPhone ?? string.Empty,
                nameof(payerPhone),
                "Payer phone is invalid.");

            return;
        }

        if (network is not null || !string.IsNullOrWhiteSpace(payerPhone))
            throw new DomainException("Only mobile money payments have a network and payer phone.");

        Method = method;
        Network = null;
        PayerPhone = null;
    }

    private void SetAmount(long amountPesewas)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amountPesewas);
        AmountPesewas = amountPesewas;
    }

    private void SetProviderReference(string providerReference)
    {
        ProviderReference = Guard.AgainstBadString(
            providerReference,
            100,
            nameof(providerReference),
            Regexes.AlphaNumericRegex,
            "Provider reference is invalid.");
    }
}
