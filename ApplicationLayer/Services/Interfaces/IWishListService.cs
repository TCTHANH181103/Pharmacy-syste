using ApplicationLayer.DTO;

namespace ApplicationLayer.Services.Interfaces
{
    public interface IWishListService
    {
        Task<bool> ToggleAsync(int userId, int productId);
        Task<IEnumerable<ProductDTO>> GetFavoritesAsync(int userId);
    }
}







