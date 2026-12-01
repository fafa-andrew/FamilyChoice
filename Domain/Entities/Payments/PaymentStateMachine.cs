using Domain.Exceptions;
using Stateless;

namespace Domain.Entities.Payments;

public sealed class PaymentStateMachine
{
    private readonly StateMachine<PaymentStatus, PaymentStatusTrigger> _sm;

    public PaymentStateMachine(Payment payment)
    {
        _sm = new StateMachine<PaymentStatus, PaymentStatusTrigger>(
            () => payment.Status,
            payment.SetStatus);

        Configure();
    }

    public bool CanFire(PaymentStatusTrigger trigger) => _sm.CanFire(trigger);

    public void Fire(PaymentStatusTrigger trigger)
    {
        _sm.Fire(trigger);
    }

    private void Configure()
    {
        _sm.Configure(PaymentStatus.Succeeded)
            .Permit(PaymentStatusTrigger.Refund, PaymentStatus.Refunded);

        _sm.Configure(PaymentStatus.Refunded);

        _sm.OnUnhandledTrigger((state, trigger) =>
            throw new StateTransitionException($"A payment that is {state} can't be moved with {trigger}."));
    }
}
