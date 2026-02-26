using ApplicationLayer.DTO;
using ApplicationLayer.Services.Interfaces;
using AutoMapper;
using Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Services.Implementations
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepo;
        private readonly ICartItemRepository _cartItemRepo;
        private readonly IProductRepository _productRepo;
        private readonly IMapper _mapper;

        public CartService(ICartRepository cartRepo, IProductRepository productRepo, IMapper mapper, ICartItemRepository cartItemRepo)
        {
            _cartRepo = cartRepo;
            _productRepo = productRepo;
            _mapper = mapper;
            _cartItemRepo = cartItemRepo;
        }

        public async Task AddItemAsync(int userId, int productId, int quantity = 1)
        {
            if (quantity <= 0) quantity = 1;

            // Lấy/tạo Cart (tracking để EF tự gán FK)
            var cart = await _cartRepo.GetByUserAsync(userId, includeItems: true);
            if (cart == null)
            {
                cart = new DomainLayer.Entities.Cart { UserId = userId };
                await _cartRepo.AddAsyncNoSave(cart);
                cart.CartItems = new List<DomainLayer.Entities.CartItem>();
            }

            // Kiểm tra sản phẩm + lấy giá bán hiện tại
            var product = await _productRepo
                .GetQueryable()
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductId == productId);
            if (product == null) throw new InvalidOperationException("Sản phẩm không tồn tại.");

            // Upsert item
            var item = cart.CartItems.FirstOrDefault(i => i.ProductId == productId);
            if (item == null)
            {
                cart.CartItems.Add(new DomainLayer.Entities.CartItem
                {
                    ProductId = productId,
                    Quantity = quantity,
                    UnitPrice = product.SalePrice
                });
            }
            else
            {
                item.Quantity += quantity;
                item.UnitPrice = product.SalePrice;
                _cartRepo.UpdateNoSave(cart); // hoặc UpdateNoSave(item)
            }

            await _cartRepo.SaveChangesAsync(); // commit 1 lần
        }

        public async Task<CartDTO> GetCurrentAsync(int userId)
        {
            var cart = await _cartRepo.GetByUserAsync(userId, includeItems: true);
            return cart == null ? new CartDTO() : _mapper.Map<CartDTO>(cart);
        }

        public async Task<int> CountItemsAsync(int userId)
        {
            var dto = await GetCurrentAsync(userId);
            return dto.TotalQuantity;
        }

        public async Task RemoveItemAsync(int userId, int productId)
        {
            var cart = await _cartRepo.GetByUserAsync(userId, includeItems: true);
            if (cart == null) return;

            var item = cart.CartItems.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                _cartItemRepo.RemoveNoSave(item);             // dùng repo item
                await _cartItemRepo.SaveChangesAsync();       // commit
            }
        }

        public async Task ClearAsync(int userId)
        {
            var cart = await _cartRepo.GetByUserAsync(userId, includeItems: true);
            if (cart?.CartItems?.Any() != true) return;

            _cartItemRepo.RemoveRangeNoSave(cart.CartItems);  // xoá nhiều item
            await _cartItemRepo.SaveChangesAsync();           // commit
        }

        public async Task ChangeQtyAsync(int userId, int productId, string op)
        {
            var cart = await _cartRepo.GetByUserAsync(userId, includeItems: true);
            if (cart == null) return;

            var item = cart.CartItems.FirstOrDefault(i => i.ProductId == productId);
            if (item == null) return;

            var delta = op?.ToLower() == "dec" ? -1 : 1;

            // (optional) kiểm tra tồn kho
            var stock = await _productRepo.GetQueryable()
                          .Where(p => p.ProductId == productId)
                          .Select(p => p.Quantity)
                          .FirstOrDefaultAsync();

            var newQty = item.Quantity + delta;
            if (newQty <= 0)
            {
                _cartItemRepo.RemoveNoSave(item);
            }
            else
            {
                // chặn vượt tồn kho (nếu muốn)
                if (stock > 0 && newQty > stock) newQty = stock;
                item.Quantity = newQty;
                _cartItemRepo.UpdateNoSave(item);
            }

            await _cartItemRepo.SaveChangesAsync();
        }

    }
}
