using DomainLayer.Entities;

namespace Infrastructure.Repositories.Interfaces;

public interface IBannerRepository : IGenericRepository<Banner>
{
    Task<IEnumerable<Banner>> GetActiveBannersByPositionAsync(string positionPrefix);
}









