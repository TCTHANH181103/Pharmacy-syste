using ApplicationLayer.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Services.Interfaces
{
    public interface ICartService
    {
        Task AddItemAsync(int userId, int productId, int quantity = 1);
        Task<CartDTO> GetCurrentAsync(int userId);
        Task<int> CountItemsAsync(int userId);
        Task RemoveItemAsync(int userId, int productId);
        Task ClearAsync(int userId);
        Task ChangeQtyAsync(int userId, int productId, string op);
    }
}
