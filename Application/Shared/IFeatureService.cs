namespace Application.Shared;

public interface IFeatureService<T> where T : class
{
    Task<T> CreateAsync(T dto, CancellationToken ct = default);
    Task UpdateAsync(T dto, CancellationToken ct = default);
}