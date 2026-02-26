using DomainLayer.Entities;
using System.Linq.Expressions;

namespace Infrastructure.Repositories.Interfaces
{
    public interface IVoucherRepository : IGenericRepository<Voucher>
    {
        Task<(List<Voucher> Items, int Total)> GetVouchersPagedCoreAsync(int page, int size);
        Task<Voucher?> GetByConditionAsync(Expression<Func<Voucher, bool>> predicate);
    }
}
