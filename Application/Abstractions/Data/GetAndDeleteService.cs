using Application.Abstractions.Data.Repositories;
using Application.Shared;
using Domain.Shared;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Application.Abstractions.Data;

public class GetAndDeleteService<TEntity, TDto>(
    IBaseRepository<TEntity> baseRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper
    )
    : IGetAndDeleteService<TEntity, TDto>
    where TEntity : BaseEntity
{
    public async Task<IReadOnlyList<TDto>> AllAsync(
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? query,
        bool track = false)
    {
        var results = baseRepository.All(query, track);
        var dto = mapper.Map<IReadOnlyList<TDto>>(await results.ToListAsync());
        return dto;
    }

    public async Task<PagedResultDto<TDto>> AllByPageAsync(
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? query = null,
        int skip = 1,
        int take = 20,
        bool track = false)
    {
        var (records, total) = baseRepository.AllByPage(OrderedQuery, skip, take, track);

        var list = await records.ToListAsync();
        var items = mapper.Map<IReadOnlyList<TDto>>(list);
        return new PagedResultDto<TDto>(items, total, skip, take);

        IQueryable<TEntity> OrderedQuery(IQueryable<TEntity> q)
        {
            var q2 = query?.Invoke(q) ?? q;
            return q2.OrderByDescending(x => x.Id);
        }
    }

    public async Task<TDto> GetAsync(
        int id, 
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? query = null, 
        bool track = false, 
        CancellationToken ct = default)
    {
        var result = await baseRepository.GetAsync(id, track, query, ct);
        return mapper.Map<TDto>(result);
    }
    
    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        await baseRepository.DeleteAsync(id);
        await unitOfWork.SaveChangesAsync(ct);
    }
}