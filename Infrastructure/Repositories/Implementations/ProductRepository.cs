using DomainLayer.Entities;
using Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Implementations
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(PharmacyStoreDbContext context) : base(context){ }

        public override async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _dbSet
                .Include(p => p.Category)
                .Include(p => p.Images)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<(List<Product> Items, int Total)> GetProductsPagedCoreAsync(int page, int size)
        {
            page = Math.Max(1, page);
            size = size <= 0 ? 10 : size;

            var query = _dbSet
                .Include(p => p.Images)
                .Include(p => p.Category)
                .AsNoTracking()
                .OrderByDescending(p => p.ProductId);

            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * size).Take(size).ToListAsync();
            return (items, total);
        }

        public async Task<(List<Product> Items, int Total)> GetProductsPagedByCategoryCoreAsync(int categoryId, int page, int pageSize)
        {
            page = Math.Max(1, page);
            pageSize = pageSize <= 0 ? 10 : pageSize;

            var query = _dbSet
                .Include(p => p.Images)
                .Include(p => p.Category)
                .AsNoTracking()
                .Where(p => p.CategoryId == categoryId)
                .OrderByDescending(p => p.ProductId);

            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return (items, total);
        }

        public async Task<Product?> GetByIdWithImagesAsync(int id)
        {
            return await _dbSet
                .Include(p => p.Category)
                .Include(p => p.Images)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductId == id);
        }

        public async Task<List<Product>> GetNewestWithImagesAsync(int count)
        {
            return await _dbSet
                .Include(p => p.Category)
                .Include(p => p.Images)
                .AsNoTracking()
                .OrderByDescending(p => p.CreatedAt ?? DateTime.MinValue)
                .Take(count)
                .ToListAsync();
        }

        public async Task ChangeStockAsync(int productId, int delta, bool autoSave = true)
        {
            // Lấy sản phẩm hiện tại (tracking)
            var product = await _context.Set<Product>()
                                        .FirstOrDefaultAsync(p => p.ProductId == productId);

            if (product == null)
                throw new InvalidOperationException($"Không tìm thấy sản phẩm (ID={productId}).");

            // product.Quantity thường là int (hoặc int?)
            var current = product.Quantity;
            var newQty = current + delta;

            if (newQty < 0)
                throw new InvalidOperationException($"Không đủ tồn kho. Hiện có {current}, yêu cầu {Math.Abs(delta)}.");

            product.Quantity = newQty;

            // EF tracking sẽ biết entity đã đổi, chỉ cần SaveChanges nếu autoSave
            if (autoSave)
                await _context.SaveChangesAsync();
        }


        /// <summary>
        /// Lấy danh sách sản phẩm bán chạy nhất (chỉ tính các Order có PaymentStatus = 'PAID').
        /// </summary>
        public async Task<List<Product>> GetBestSellingWithImagesAsync(int take)
        {
            const string PaidStatus = "PAID";

            // 1) Lấy các ProductId bán chạy nhất (theo tổng Quantity trong OrderDetail)
            var topProductIds = await (
                from od in _context.Set<OrderDetail>()
                join o in _context.Set<Order>() on od.OrderId equals o.OrderId
                where o.PaymentStatus == PaidStatus
                group od by od.ProductId into g
                orderby g.Sum(x => x.Quantity) descending
                select g.Key
            )
            .Take(take)
            .ToListAsync();

            if (!topProductIds.Any())
                return new List<Product>();

            // 2) Lấy lại danh sách Product + include Category, Images theo các Id đó
            var products = await _dbSet
                .Include(p => p.Category)
                .Include(p => p.Images)
                .AsNoTracking()
                .Where(p => topProductIds.Contains(p.ProductId))
                .ToListAsync();

            // 3) Giữ đúng thứ tự theo "bán chạy" (theo topProductIds)
            var ordered = products
                .OrderBy(p => topProductIds.IndexOf(p.ProductId))
                .ToList();

            return ordered;
        }

        public async Task<List<Product>> GetTopByCategoryWithImagesAsync(int categoryId, int take)
        {
            return await _dbSet
                .Include(p => p.Category)
                .Include(p => p.Images)
                .AsNoTracking()
                .Where(p =>
                    // cùng category trực tiếp
                    p.CategoryId == categoryId
                    // HOẶC thuộc các category con có ParentCategoryId = categoryId
                    || (p.Category != null && p.Category.ParentCategoryId == categoryId)
                )
                .OrderByDescending(p => p.ProductId)   // hoặc CreatedAt, tuỳ bạn
                .Take(take)
                .ToListAsync();
        }
    }
}
