using ApplicationLayer.DTO;
using DomainLayer.Entities;

namespace ApplicationLayer.Services.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductDTO>> GetAllProductsAsync();
        Task<PagedResult<ProductDTO>> GetProductsPagedAsync(int page, int size);
        Task<ProductDTO?> GetProductByIdAsync(int id);
        Task<ProductDTO> CreateProductAsync(ProductDTO dto);
        Task<ProductDTO> UpdateProductAsync(ProductDTO dto);
        Task<bool> DeleteProductAsync(int id);
        Task<List<Category>> GetAllCategoriesAsync();
        Task<PagedResult<ProductDTO>> GetProductsPagedByCategoryAsync(int categoryId, int page, int pageSize);
        Task<IEnumerable<ProductDTO>> GetNewestProductsAsync(int count);

        // mới thêm
        Task<IEnumerable<ProductDTO>> GetBestSellingProductsAsync(int take);

        // lấy top sản phẩm theo category (dùng cho thiết bị y tế)
        Task<IEnumerable<ProductDTO>> GetTopByCategoryAsync(int categoryId, int take);
    }
}
