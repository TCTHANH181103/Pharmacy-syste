using DomainLayer.Entities;

namespace Infrastructure.Repositories.Interfaces
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<IEnumerable<Category>> GetAllWithRelationsAsync();
        Task<Category?> GetByIdWithRelationsAsync(int id);

        Task<bool> DeleteCategorySafeAsync(int id);          // Xóa có kiểm tra ràng buộc + reseed
        Task<bool> CategoryExistsAsync(int id);
        Task<bool> CategoryNameExistsAsync(string categoryName, int? excludeId = null);

        Task<IEnumerable<Category>> GetParentCategoriesAsync();
        Task<IEnumerable<Category>> GetRootWithChildrenAsync();
    }
}



