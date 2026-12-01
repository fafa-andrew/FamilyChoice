namespace Application.Abstractions.Notifications;

public interface IEmailFactory
{
    EmailMessage GetNewSignUpEmail(string fullName, string emailAddress, string activationUrl);
    EmailMessage GetWelcomeEmail(string fullName, string emailAddress);
    EmailMessage GetForgotPasswordEmail(string fullName, string emailAddress, string resetUrl);
}