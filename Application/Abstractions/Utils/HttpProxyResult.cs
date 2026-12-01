namespace Application.Abstractions.Utils;

public sealed record HttpProxyResult(int StatusCode, string Body, bool IsSuccess);