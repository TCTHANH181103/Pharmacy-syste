using ApplicationLayer.Services.Interfaces;
using DomainLayer.Entities;
using Infrastructure.Repositories.Interfaces;

namespace ApplicationLayer.Services.Implementations
{
    public class NewsService : INewsService
    {
        private readonly INewsRepository _newsDao;

        public NewsService(INewsRepository newsDao)
        {
            _newsDao = newsDao;
        }

        // ✅ NEW: return all (both active/inactive)
        public async Task<List<News>> GetAllNewsAsync()
        {
            return await _newsDao.GetAllNewsAsync();
        }

        public async Task<List<News>> GetActiveNewsAsync()
        {
            return await _newsDao.GetActiveNewsAsync();
        }

        public async Task<News?> GetNewsByIdAsync(int id)
        {
            return await _newsDao.GetNewsByIdAsync(id);
        }

        public async Task AddNewsAsync(News news)
        {
            await _newsDao.AddNewsAsync(news);
        }

        public async Task UpdateNewsAsync(News news)
        {
            await _newsDao.UpdateNewsAsync(news);
        }

        public async Task DeleteNewsAsync(int id)
        {
            await _newsDao.DeleteNewsAsync(id);
        }
    }
}
