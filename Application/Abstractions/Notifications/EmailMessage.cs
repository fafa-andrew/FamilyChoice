namespace Application.Abstractions.Notifications;

public sealed record EmailMessage(
    string Subject,
    EmailSender SenderEmail,
    string RecipientEmail,
    string RecipientName,
    string Template,
    IReadOnlyDictionary<string, string>? TemplateParams = null
);