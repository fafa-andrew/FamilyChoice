namespace Application.Shared;

public record ApiResponse<T>(
    bool Success,
    T? Data = default,
    string? Message = null
);

public record ApiResponse(
    bool Success,
    string? Message = null
);