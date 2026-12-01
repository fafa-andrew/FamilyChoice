namespace Application.Abstractions.Notifications;

public interface ISmsService
{
    Task<bool> SendAsync(string recipient, string message);
}