using ApplicationLayer.DTO;
using DomainLayer.Entities;

namespace ApplicationLayer.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDTO>> GetAllAsync();
        Task<CategoryDTO?> GetByIdAsync(int id);

        Task<CategoryDTO> CreateAsync(CategoryDTO dto);
        Task<CategoryDTO> UpdateAsync(CategoryDTO dto);
        Task<bool> DeleteAsync(int id);

        Task<bool> ExistsAsync(int id);
        Task<bool> NameExistsAsync(string categoryName, int? excludeId = null);

        Task<IEnumerable<CategoryDTO>> GetParentsAsync();
        Task<IEnumerable<CategoryDTO>> GetRootWithChildrenAsync();
    }
}



