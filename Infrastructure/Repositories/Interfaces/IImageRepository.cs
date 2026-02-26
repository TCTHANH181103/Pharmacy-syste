using DomainLayer.Entities;

namespace Infrastructure.Repositories.Interfaces
{
    public interface IImageRepository
    {
        Task<Image?> GetImageByIdAsync(int imageId);
        Task<Image> CreateImageAsync(int productId, string imageUrl, bool isMain = false);
        Task<bool> DeleteImageByIdAsync(int imageId);
        Task<List<Image>> GetImagesByProductIdAsync(int productId);
        Task<bool> SetMainImageAsync(int productId, int imageId);
    }
}
