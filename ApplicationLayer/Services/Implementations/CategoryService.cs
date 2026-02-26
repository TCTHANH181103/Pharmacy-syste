using ApplicationLayer.DTO;
using ApplicationLayer.Services.Interfaces;
using AutoMapper;
using DomainLayer.Entities;
using Infrastructure.Repositories.Interfaces;


namespace ApplicationLayer.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepo;
        private readonly IMapper _mapper;

        public CategoryService(ICategoryRepository categoryRepo, IMapper mapper)
        {
            _categoryRepo = categoryRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CategoryDTO>> GetAllAsync()
        {
            var entities = await _categoryRepo.GetAllWithRelationsAsync();
            return _mapper.Map<List<CategoryDTO>>(entities);
        }

        public async Task<CategoryDTO?> GetByIdAsync(int id)
        {
            var entity = await _categoryRepo.GetByIdWithRelationsAsync(id);
            return _mapper.Map<CategoryDTO?>(entity);
        }

        public async Task<CategoryDTO> CreateAsync(CategoryDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CategoryName))
                throw new ArgumentException("Tên danh mục không được để trống.");

            if (await _categoryRepo.CategoryNameExistsAsync(dto.CategoryName))
                throw new InvalidOperationException("Tên danh mục đã tồn tại.");

            var entity = _mapper.Map<Category>(dto);
            var created = await _categoryRepo.AddAsync(entity); // repo generic tự SaveChanges
            return _mapper.Map<CategoryDTO>(created);
        }

        public async Task<CategoryDTO> UpdateAsync(CategoryDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CategoryName))
                throw new ArgumentException("Tên danh mục không được để trống.");

            if (!await _categoryRepo.CategoryExistsAsync(dto.CategoryId))
                throw new InvalidOperationException("Danh mục không tồn tại.");

            if (await _categoryRepo.CategoryNameExistsAsync(dto.CategoryName, dto.CategoryId))
                throw new InvalidOperationException("Tên danh mục đã tồn tại.");

            // Không cho chọn chính nó làm cha
            if (dto.ParentCategoryId.HasValue && dto.ParentCategoryId.Value == dto.CategoryId)
                throw new InvalidOperationException("Danh mục cha không hợp lệ.");

            var entity = _mapper.Map<Category>(dto);
            var updated = await _categoryRepo.UpdateAsync(entity);
            return _mapper.Map<CategoryDTO>(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (!await _categoryRepo.CategoryExistsAsync(id))
                return false;

            return await _categoryRepo.DeleteCategorySafeAsync(id);
        }

        public Task<bool> ExistsAsync(int id) => _categoryRepo.CategoryExistsAsync(id);

        public Task<bool> NameExistsAsync(string categoryName, int? excludeId = null)
            => _categoryRepo.CategoryNameExistsAsync(categoryName, excludeId);

        public async Task<IEnumerable<CategoryDTO>> GetParentsAsync()
        {
            var parents = await _categoryRepo.GetParentCategoriesAsync();
            return _mapper.Map<List<CategoryDTO>>(parents);
        }

        public async Task<IEnumerable<CategoryDTO>> GetRootWithChildrenAsync()
        {
            var roots = await _categoryRepo.GetRootWithChildrenAsync();
            return _mapper.Map<List<CategoryDTO>>(roots);
        }
    }
}



