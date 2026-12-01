namespace Domain.Shared;

public interface IDomainEventBus
{
    Task PublishAsync<T>(T evt, CancellationToken ct = default) where T : IDomainEvent;
}