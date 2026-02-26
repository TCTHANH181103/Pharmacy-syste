using DomainLayer.Entities;

namespace Infrastructure.Repositories.Interfaces
{
    public interface IWishListRepository : IGenericRepository<WishList>
    {
        Task<WishList?> FindAsync(int userId, int productId);
    }
}







