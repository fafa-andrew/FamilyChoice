namespace Domain.Shared;

public class OwnedBaseEntity : BaseEntity, IOwnedEntity
{
    public int CustomerId { get; private set; }

    protected void SetCustomerId(int customerId)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(customerId);
        CustomerId = customerId;
    }
}