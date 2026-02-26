using ApplicationLayer.DTO;
using ApplicationLayer.Services.Interfaces;
using AutoMapper;
using DomainLayer.Entities;
using Infrastructure.Repositories.Interfaces;

namespace ApplicationLayer.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepo;              // repo đặc thù
        private readonly IGenericRepository<Category> _categoryRepo;          // repo generic
        private readonly IMapper _mapper;

        public ProductService(IProductRepository productRepo,
                              IGenericRepository<Category> categoryRepo,
                              IMapper mapper)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
            _mapper = mapper;
        }

        public async Task<List<ProductDTO>> GetAllProductsAsync()
        {
            var entities = await _productRepo.GetAllAsync();
            return _mapper.Map<List<ProductDTO>>(entities);
        }

        public async Task<PagedResult<ProductDTO>> GetProductsPagedAsync(int page, int size)
        {
            var (items, total) = await _productRepo.GetProductsPagedCoreAsync(page, size);
            return new PagedResult<ProductDTO>
            {   
                Items = _mapper.Map<List<ProductDTO>>(items),
                PageNumber = Math.Max(1, page),
                PageSize = size <= 0 ? 10 : size,
                TotalItems = total
            };
        }

        public async Task<ProductDTO?> GetProductByIdAsync(int id)
        {
            var entity = await _productRepo.GetByIdWithImagesAsync(id);
            return _mapper.Map<ProductDTO?>(entity);
        }

        public async Task<ProductDTO> CreateProductAsync(ProductDTO dto)
        {
            var entity = _mapper.Map<Product>(dto);
            entity.CreatedAt = DateTime.Now;
            var created = await _productRepo.AddAsync(entity);
            return _mapper.Map<ProductDTO>(created);
        }

        public async Task<ProductDTO> UpdateProductAsync(ProductDTO dto)
        {
            var entity = _mapper.Map<Product>(dto);
            var updated = await _productRepo.UpdateAsync(entity);
            return _mapper.Map<ProductDTO>(updated);
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var entity = await _productRepo.GetByIdAsync(id);
            if (entity == null) return false;
            await _productRepo.DeleteAsync(entity);
            return true;
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            var cats = await _categoryRepo.GetAllAsync();
            return cats.ToList();
        }

        public async Task<PagedResult<ProductDTO>> GetProductsPagedByCategoryAsync(int categoryId, int page, int pageSize)
        {
            var (items, total) = await _productRepo.GetProductsPagedByCategoryCoreAsync(categoryId, page, pageSize);
            return new PagedResult<ProductDTO>
            {
                Items = _mapper.Map<List<ProductDTO>>(items),
                TotalItems = total,
                PageNumber = Math.Max(1, page),
                PageSize = pageSize <= 0 ? 10 : pageSize
            };
        }

        public async Task<IEnumerable<ProductDTO>> GetNewestProductsAsync(int count)
        {
            var entities = await _productRepo.GetNewestWithImagesAsync(count);
            return _mapper.Map<List<ProductDTO>>(entities);
        }

        // 🔥 MỚI: Lấy sản phẩm bán chạy nhất
        public async Task<IEnumerable<ProductDTO>> GetBestSellingProductsAsync(int take)
        {
            var entities = await _productRepo.GetBestSellingWithImagesAsync(take);
            return _mapper.Map<List<ProductDTO>>(entities);
        }

        public async Task<IEnumerable<ProductDTO>> GetTopByCategoryAsync(int categoryId, int take)
        {
            var entities = await _productRepo.GetTopByCategoryWithImagesAsync(categoryId, take);
            return _mapper.Map<List<ProductDTO>>(entities);
        }
    }
}
