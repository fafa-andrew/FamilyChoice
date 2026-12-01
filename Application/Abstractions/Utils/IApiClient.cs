namespace Application.Abstractions.Utils;

public interface IApiClient
{
    Task<HttpProxyResult> SendAsync(
        string url,
        string apiKey,
        HttpMethod method,
        string payload,
        CancellationToken ct = default);

    Task<HttpProxyResult> TallyCallAsync(
        string url,
        HttpMethod method,
        string payload,
        CancellationToken ct = default);
}