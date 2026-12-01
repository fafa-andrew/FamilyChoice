namespace Application.Abstractions.Identity;

public sealed record UserContext(
    int UserId, 
    bool IsRootAdmin, 
    bool IsBackgroundWorker);