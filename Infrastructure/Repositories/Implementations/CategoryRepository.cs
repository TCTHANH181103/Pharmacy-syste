using System.Linq;
using DomainLayer.Entities;
using Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Implementations
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(PharmacyStoreDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Category>> GetAllWithRelationsAsync()
        {
            return await _dbSet
                .AsNoTracking()
                .Include(c => c.ParentCategory)
                .Include(c => c.InverseParentCategory)
                .Include(c => c.Products)
                .OrderBy(c => c.CategoryId)
                .ToListAsync();
        }

        public async Task<Category?> GetByIdWithRelationsAsync(int id)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(c => c.ParentCategory)
                .Include(c => c.InverseParentCategory)
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.CategoryId == id);
        }

        public async Task<bool> DeleteCategorySafeAsync(int id)
        {
            // Không cho xóa nếu còn sản phẩm
            var hasProducts = await _context.Products.AnyAsync(p => p.CategoryId == id);
            if (hasProducts) return false;

            // Không cho xóa nếu còn category con (tránh lỗi FK)
            var hasChildren = await _dbSet.AnyAsync(c => c.ParentCategoryId == id);
            if (hasChildren) return false;

            var category = await _dbSet.FindAsync(id);
            if (category is null) return false;

            _dbSet.Remove(category);
            await _context.SaveChangesAsync();

            await ReseedCategoryIdentityAsync();   // tùy DBMS, có thể bỏ nếu không cần
            return true;
        }

        public Task<bool> CategoryExistsAsync(int id)
            => _dbSet.AnyAsync(c => c.CategoryId == id);

        public async Task<bool> CategoryNameExistsAsync(string categoryName, int? excludeId = null)
        {
            var query = _dbSet.Where(c => c.CategoryName.ToLower() == categoryName.ToLower());
            if (excludeId.HasValue) query = query.Where(c => c.CategoryId != excludeId.Value);
            return await query.AnyAsync();
        }

        public async Task<IEnumerable<Category>> GetParentCategoriesAsync()
        {
            return await _dbSet
                .AsNoTracking()
                .Where(c => c.ParentCategoryId == null)
                .OrderBy(c => c.CategoryName)
                .ToListAsync();
        }

        public async Task<IEnumerable<Category>> GetRootWithChildrenAsync()
        {
            return await _dbSet
                .AsNoTracking()
                .Where(c => c.ParentCategoryId == null)
                .Include(c => c.InverseParentCategory) // children 1 cấp
                .OrderBy(c => c.CategoryName)
                .ToListAsync();
        }

        /// <summary>
        /// Đặt lại IDENTITY của bảng Category về MAX(CategoryID) hiện có.
        /// Lần insert tiếp theo sẽ là MAX + 1.
        /// </summary>
        private async Task ReseedCategoryIdentityAsync()
        {
            var maxId = await _dbSet.Select(c => (int?)c.CategoryId).MaxAsync() ?? 0;

            // Chú ý: tên bảng phải đúng với tên thực tế trong DB (ví dụ: Category/Categories)
            await _context.Database.ExecuteSqlRawAsync(
                "DBCC CHECKIDENT ('[Category]', RESEED, {0});", maxId);
        }

    }
}
