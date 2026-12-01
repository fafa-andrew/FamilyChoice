namespace Application.Shared;

public abstract class BaseDto
{
    public int Id { get; init; }
    public DateTime CreatedOn { get; init; }
    public DateTime? ModifiedOn { get; init; }
}