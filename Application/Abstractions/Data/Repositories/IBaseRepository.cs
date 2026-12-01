namespace Application.Abstractions.Data.Repositories
{
    public interface IBaseRepository<T> where T : class
    { 
        IQueryable<T> All(Func<IQueryable<T>, IQueryable<T>>? query = null, bool track = false);
        (IQueryable<T> records, int total) AllByPage(
            Func<IQueryable<T>, IQueryable<T>>? query = null,
            int skip = 0, 
            int take = 20, 
            bool track = false);

        Task<T> GetAsync(
            int id,
            bool track = false,
            Func<IQueryable<T>, IQueryable<T>>? query = null,
            CancellationToken ct = default);
        
        Task AddAsync(T entity);
        
        Task DeleteAsync(int id);
        
        void Delete(T entity);
        
        void DeleteRange(IEnumerable<T> entities);
    }
}