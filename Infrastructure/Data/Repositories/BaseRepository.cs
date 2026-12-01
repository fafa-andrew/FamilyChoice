using Application.Abstractions.Data;
using Application.Abstractions.Data.Repositories;
using Domain.Shared;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Repositories;

public class BaseRepository<T>(ApplicationDbContext db) : IBaseRepository<T>
    where T : BaseEntity
{
    public IQueryable<T> All(Func<IQueryable<T>, IQueryable<T>>? query = null, bool track = false)
    {
        var baseQuery = track
            ? db.Set<T>()
            : db.Set<T>().AsNoTracking();
        
        return query is not null ? query(baseQuery) : baseQuery;
    }

    public (IQueryable<T>, int) AllByPage(
        Func<IQueryable<T>, IQueryable<T>>? query = null, 
        int skip = 0, 
        int take = 20, 
        bool track = false)
    {
        var baseQuery = track
            ? db.Set<T>()
            : db.Set<T>().AsNoTracking();
        
        var result = query is not null ? query(baseQuery) : baseQuery;
        
        var total = result.Count();
        var pagedResult = result.Skip((skip - 1) * take).Take(take);
        return (pagedResult, total);
    }

    public async Task<T> GetAsync(
        int id,
        bool track = false,
        Func<IQueryable<T>, IQueryable<T>>? query = null,
        CancellationToken ct = default)
    {
        IQueryable<T> baseQuery = db.Set<T>();

        if (!track) baseQuery = baseQuery.AsNoTracking();
        if (query is not null) baseQuery = query(baseQuery);

        var entity = await baseQuery.SingleOrDefaultAsync(x => x.Id == id, ct);
        return entity ?? throw new RecordNotFoundException($"Entity {typeof(T).Name} with Id={id} not found");
    }
    
    public async Task AddAsync(T entity) => await db.Set<T>().AddAsync(entity);

    public async Task DeleteAsync(int id)
    {
        var query = db.Set<T>();
        var entity = await query.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null) throw new RecordNotFoundException($"Entity {nameof(T)} with Id={id} not found");
        
        db.Set<T>().Remove(entity);
    }

    public void Delete(T entity)
    {
        if (entity is null) throw new RecordNotFoundException($"Entity {nameof(T)} is null");
        db.Set<T>().Remove(entity);
    }
    
    public void DeleteRange(IEnumerable<T> entities)
    {
        db.Set<T>().RemoveRange(entities);
    }
}
