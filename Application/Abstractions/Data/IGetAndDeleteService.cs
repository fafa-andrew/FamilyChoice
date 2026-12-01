using Application.Shared;

namespace Application.Abstractions.Data;

public interface IGetAndDeleteService<TEntity, TDto> where TEntity : class
{
    Task<IReadOnlyList<TDto>> AllAsync(
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? query = null,
        bool track = false);

    Task<PagedResultDto<TDto>> AllByPageAsync(
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? query = null,
        int skip = 1,
        int take = 20,
        bool track = false);
    
    Task<TDto> GetAsync(int id, Func<IQueryable<TEntity>, IQueryable<TEntity>>? query = null, bool track = false, CancellationToken ct = default);
    
    Task DeleteAsync(int id, CancellationToken ct = default);
}