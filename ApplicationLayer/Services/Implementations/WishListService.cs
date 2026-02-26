using ApplicationLayer.DTO;
using ApplicationLayer.Services.Interfaces;
using AutoMapper;
using DomainLayer.Entities;
using Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApplicationLayer.Services.Implementations
{
    public class WishListService : IWishListService
    {
        private readonly IWishListRepository _wishRepo;
        private readonly IProductRepository _productRepo;
        private readonly IMapper _mapper;

        public WishListService(IWishListRepository wishRepo, IProductRepository productRepo, IMapper mapper)
        {
            _wishRepo = wishRepo;
            _productRepo = productRepo;
            _mapper = mapper;
        }

        public async Task<bool> ToggleAsync(int userId, int productId)
        {
            var existing = await _wishRepo.FindAsync(userId, productId);
            if (existing != null)
            {
                await _wishRepo.DeleteAsync(existing);
                return false; // removed
            }
            await _wishRepo.AddAsync(new WishList { UserId = userId, ProductId = productId });
            return true; // added
        }

        public async Task<IEnumerable<ProductDTO>> GetFavoritesAsync(int userId)
        {
            // Get productIds in wishlist
            var query = _wishRepo.GetQueryable().Where(w => w.UserId == userId).Select(w => w.ProductId!.Value);
            var products = await _productRepo.GetQueryable()
                .Where(p => query.Contains(p.ProductId))
                .Include(p => p.Images)
                .ToListAsync();
            return _mapper.Map<IEnumerable<ProductDTO>>(products);
        }
    }
}







