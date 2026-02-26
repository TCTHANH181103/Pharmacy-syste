using DomainLayer.Entities;
using Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Implementations
{
    public class WishListRepository : GenericRepository<WishList>, IWishListRepository
    {
        public WishListRepository(PharmacyStoreDbContext context) : base(context) { }

        public async Task<WishList?> FindAsync(int userId, int productId)
        {
            return await _context.WishLists
                .AsNoTracking()
                .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId);
        }
    }
}







