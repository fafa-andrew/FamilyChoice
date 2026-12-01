namespace Application.Abstractions.Notifications;

public interface IEmailService
{
    Task SendAsync(EmailMessage emailMessage, CancellationToken ct = default);
}