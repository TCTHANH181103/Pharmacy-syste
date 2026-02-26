using DomainLayer.Entities;
using Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.Implementations
{
    public class CartRepository : GenericRepository<Cart>, ICartRepository
    {
        public CartRepository(PharmacyStoreDbContext context) : base(context) { }

        public async Task<Cart?> GetByUserAsync(int userId, bool includeItems = true)
        {
            var q = _context.Carts.AsQueryable();
            if (includeItems)
                q = q.Include(c => c.CartItems).ThenInclude(i => i.Product).ThenInclude(p => p.Images);
            return await q.FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public Task<CartItem?> GetItemAsync(int cartId, int productId)
            => _context.CartItems.FirstOrDefaultAsync(i => i.CartId == cartId && i.ProductId == productId);
    }
}
