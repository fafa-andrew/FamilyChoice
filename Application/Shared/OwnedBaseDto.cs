namespace Application.Shared;

public abstract class OwnedBaseDto : BaseDto
{
    public int CustomerId { get; set; }
}