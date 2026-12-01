namespace Domain.Shared;

public abstract class BaseEntity
{
    public int Id { get; private set; }
    public DateTime CreatedOn { get; private set; }
    public DateTime? ModifiedOn { get; private set; }
    
    public void SetCreatedOn(DateTime createdOn)
    {
        CreatedOn = createdOn;
    }
    
    public void SetModifiedOn(DateTime modifiedOn)
    {
        ModifiedOn = modifiedOn;
    }
}