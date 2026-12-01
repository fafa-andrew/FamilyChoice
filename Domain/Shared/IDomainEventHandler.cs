namespace Domain.Shared;

public interface IDomainEventHandler<in T> where T : IDomainEvent
{
    Task HandleAsync(T evt, CancellationToken ct = default);
}