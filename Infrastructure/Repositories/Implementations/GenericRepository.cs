using DomainLayer.Entities;
using Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Implementations
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly PharmacyStoreDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(PharmacyStoreDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        // ===== Reads =====
        public virtual async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.AsNoTracking().ToListAsync();
        public async Task<T?> GetByIdAsync<TKey>(TKey id) => await _dbSet.FindAsync(id);
        public IQueryable<T> GetQueryable() => _dbSet.AsQueryable();


        // ===== Writes (tự SaveChanges) =====
        public async Task<T> AddAsync(T entity)
        {
            var entry = await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entry.Entity;
        }

        public async Task<T> UpdateAsync(T entity)
        {
            _dbSet.Update(entity);                     
            await _context.SaveChangesAsync();         
            return entity;
        }

        public async Task DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }
        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();


        //public virtual async Task<IEnumerable<T>> SearchAsync(string searchTerm)
        //{
        //    return await _dbSet.ToListAsync();
        //}

        // ===== Writes (KHÔNG SaveChanges) =====
        public async Task AddAsyncNoSave(T entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public async Task AddRangeAsyncNoSave(IEnumerable<T> entities)
        {
            await _dbSet.AddRangeAsync(entities);
        }

        public void UpdateNoSave(T entity)
        {
            _dbSet.Update(entity);
        }

        public void UpdateRangeNoSave(IEnumerable<T> entities)
        {
            _dbSet.UpdateRange(entities);
        }

        public void RemoveNoSave(T entity)
        {
            _dbSet.Remove(entity);
        }
        public void RemoveRangeNoSave(IEnumerable<T> entities)
        {
            _dbSet.RemoveRange(entities);
        }

    }
}
