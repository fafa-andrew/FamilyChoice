namespace Application.Features.Payments;

public sealed record PaymentSummary(
    int SucceededCount,
    long SucceededPesewas,
    int RefundedCount,
    long RefundedPesewas);
