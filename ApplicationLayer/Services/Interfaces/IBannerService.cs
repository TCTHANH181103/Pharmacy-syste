using ApplicationLayer.DTO;

namespace ApplicationLayer.Services.Interfaces;

public interface IBannerService
{
    Task<IEnumerable<BannerDTO>> GetAllAsync();
    Task<BannerDTO?> GetByIdAsync(int id);
    Task<BannerDTO> CreateAsync(BannerDTO dto);
    Task<BannerDTO> UpdateAsync(BannerDTO dto);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<BannerDTO>> GetActiveBannersByPositionAsync(string positionPrefix);
}





