using mvcSession2Task.Entities;
using System.Linq.Expressions;

namespace mvcSession3Task.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);
    }
}
