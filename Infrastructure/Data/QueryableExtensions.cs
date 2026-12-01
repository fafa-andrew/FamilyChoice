using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public static class QueryableExtensions
{
    private static IQueryable<T> WithTracking<T>(this IQueryable<T> query, bool track)
        where T : class
        => track ? query : query.AsNoTracking();

    private static IQueryable<T> WithIncludes<T>(
        this IQueryable<T> query,
        params Expression<Func<T, object>>[] includes)
        where T : class
    {
        if (includes is not {Length: > 0}) return query;
        foreach (var include in includes) query = query.Include(include);

        return query;
    }
    
    public static IQueryable<T> WithReadOptions<T>(
        this IQueryable<T> query,
        bool track = false,
        bool splitQuery = true,
        params Expression<Func<T, object>>[] includes)
        where T : class
    {
        query = query.WithTracking(track);
        
        if (splitQuery) query = query.AsSplitQuery();
        query = query.WithIncludes(includes);
        
        return query;
    }
}