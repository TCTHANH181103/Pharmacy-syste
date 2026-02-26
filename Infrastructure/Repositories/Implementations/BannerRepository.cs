using DomainLayer.Entities;
using Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Implementations;

public class BannerRepository : GenericRepository<Banner>, IBannerRepository
{
    public BannerRepository(PharmacyStoreDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Banner>> GetActiveBannersByPositionAsync(string positionPrefix)
    {
        var now = DateTime.Now;
        return await _dbSet
            .AsNoTracking()
            .Where(b => b.IsActive == true
                && b.Position != null
                && b.Position.StartsWith(positionPrefix)
                && (b.StartDate == null || b.StartDate <= now)
                && (b.EndDate == null || b.EndDate >= now))
            .OrderBy(b => b.Position)
            .ToListAsync();
    }
}



