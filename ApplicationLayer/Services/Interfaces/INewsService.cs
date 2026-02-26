using ApplicationLayer.DTO;
using DomainLayer.Entities;

namespace ApplicationLayer.Services.Interfaces
{
    public interface INewsService
    {
        // ✅ CHANGED: Separated GetAll and GetActive
        Task<List<News>> GetAllNewsAsync();
        Task<List<News>> GetActiveNewsAsync();

        Task<News?> GetNewsByIdAsync(int id);
        Task AddNewsAsync(News news);
        Task UpdateNewsAsync(News news);
        Task DeleteNewsAsync(int id);
    }
}
