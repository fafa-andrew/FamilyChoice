namespace Application.Abstractions.Notifications;

public interface ISlackService
{
    Task SendAsync(string msg, CancellationToken ct = default);
}