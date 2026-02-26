using DomainLayer.Entities;

namespace ApplicationLayer.Services.Interfaces
{
    public interface IImageService
    {
        Task<string> UploadImageAsync(Stream fileStream, string fileName, string contentType, string folder = "products");
        Task<string> UploadAvatarAsync(Stream fileStream, string fileName, string contentType);
        Task<bool> DeleteImageAsync(string imageUrl);
        Task<Image> CreateImageAsync(int productId, string imageUrl, bool isMain = false);
        Task<bool> DeleteImageAsync(int imageId);
        Task<List<Image>> GetImagesByProductIdAsync(int productId);
        Task<bool> SetMainImageAsync(int productId, int imageId);
    }
}
