namespace Infrastructure.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync<TKey>(TKey id);
        IQueryable<T> GetQueryable();

        // ===== Writes (auto SaveChanges) =====
        Task<T> AddAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        Task SaveChangesAsync();
       
        //Task<IEnumerable<T>> SearchAsync(string searchTerm);

        // ===== Writes (KHÔNG SaveChanges) =====
        Task AddAsyncNoSave(T entity);
        Task AddRangeAsyncNoSave(IEnumerable<T> entities);
        void UpdateNoSave(T entity);
        void UpdateRangeNoSave(IEnumerable<T> entities);
        void RemoveNoSave(T entity);
        void RemoveRangeNoSave(IEnumerable<T> entities);
    }
}
