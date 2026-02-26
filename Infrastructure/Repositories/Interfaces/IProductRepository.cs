using DomainLayer.Entities;


namespace Infrastructure.Repositories.Interfaces
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<(List<Product> Items, int Total)> GetProductsPagedCoreAsync(int page, int size);
        Task<(List<Product> Items, int Total)> GetProductsPagedByCategoryCoreAsync(int categoryId, int page, int pageSize);
        Task<Product?> GetByIdWithImagesAsync(int id); // NEW
        Task<List<Product>> GetNewestWithImagesAsync(int count);

        /// <summary>
        /// Danh sách sản phẩm bán chạy nhất (theo tổng số lượng trong các đơn đã thanh toán).
        /// </summary>
        Task<List<Product>> GetBestSellingWithImagesAsync(int take);

        /// <summary>
        /// Tăng/giảm tồn kho cho 1 sản phẩm. 
        /// delta &gt; 0 = nhập thêm, delta &lt; 0 = xuất/trừ tồn.
        /// Nếu autoSave = true thì tự SaveChanges.
        /// Ném InvalidOperationException nếu không đủ tồn khi trừ.
        /// </summary>
        Task ChangeStockAsync(int productId, int delta, bool autoSave = true);

        // lấy top sản phẩm theo category + include ảnh
        Task<List<Product>> GetTopByCategoryWithImagesAsync(int categoryId, int take);
    }
}
