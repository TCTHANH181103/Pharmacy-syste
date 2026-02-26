using DomainLayer.Entities;

namespace Infrastructure.Repositories.Interfaces
{
    public interface INewsRepository : IGenericRepository<News>
    {
        // ✅ CHANGED: Added GetAllNewsAsync for toggle
        Task<List<News>> GetAllNewsAsync();
        Task<List<News>> GetActiveNewsAsync();
        Task<News?> GetNewsByIdAsync(int id);
        Task AddNewsAsync(News news);
        Task UpdateNewsAsync(News news);
        Task DeleteNewsAsync(int id);
    }
}
