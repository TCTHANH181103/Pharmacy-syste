using DomainLayer.Entities;
using Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Implementations
{
    public class NewsRepository : GenericRepository<News>, INewsRepository
    {
        public NewsRepository(PharmacyStoreDbContext context) : base(context)
        {
        }

        // ✅ NEW: Fetch all news (active or not)
        public async Task<List<News>> GetAllNewsAsync()
        {
            return await _dbSet
                                 .OrderByDescending(n => n.CreatedAt)
                                 .ToListAsync();
        }

        public async Task<List<News>> GetActiveNewsAsync()
        {
            return await _dbSet
                                 .Where(n => n.IsActive == true)
                                 .OrderByDescending(n => n.CreatedAt)
                                 .ToListAsync();
        }

        public async Task<News?> GetNewsByIdAsync(int id)
        {
            return await _dbSet.FirstOrDefaultAsync(n => n.NewsId == id);
        }

        public async Task AddNewsAsync(News news) => await AddAsync(news);

        public async Task UpdateNewsAsync(News news) => await UpdateAsync(news);

        public async Task DeleteNewsAsync(int id)
        {
            var news = await GetByIdAsync(id);
            if (news != null)
            {
                await DeleteAsync(news);
            }
        }
    }
}
