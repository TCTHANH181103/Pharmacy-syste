using DomainLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.Interfaces
{
    public interface IPaymentRepository : IGenericRepository<Payment>
    {
        Task<Payment?> GetByConditionAsync(Expression<Func<Payment, bool>> predicate);

        Task<IList<Payment>> GetManyAsync(Expression<Func<Payment, bool>> predicate);
    }
}
