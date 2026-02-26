using DomainLayer.Entities;
using Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Infrastructure.Repositories.Implementations
{
    public class VoucherRepository : GenericRepository<Voucher>, IVoucherRepository
    {
        public VoucherRepository(PharmacyStoreDbContext context) : base(context) { }

        public async Task<(List<Voucher> Items, int Total)> GetVouchersPagedCoreAsync(int page, int size)
        {
            page = Math.Max(1, page);
            size = size <= 0 ? 10 : size;

            var query = _dbSet
                .AsNoTracking()
                .OrderByDescending(v => v.VoucherId);

            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * size).Take(size).ToListAsync();

            return (items, total);
        }
        public async Task<Voucher?> GetByConditionAsync(Expression<Func<Voucher, bool>> predicate)
        {
            return await _dbSet.AsNoTracking().FirstOrDefaultAsync(predicate);
        }

    }
}
