namespace Application.Abstractions.Identity.Auth;

public interface IUserProvider
{
    UserContext CurrentUser { get; }
}