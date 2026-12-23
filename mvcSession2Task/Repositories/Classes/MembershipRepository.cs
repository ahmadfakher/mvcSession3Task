using Microsoft.EntityFrameworkCore;
using mvcSession2Task.Contexts;
using mvcSession2Task.Entities;
using mvcSession3Task.Repositories.Interfaces;
using System.Linq.Expressions;

namespace mvcSession3Task.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Memberships.AnyAsync(predicate, ct);
        }
    }
}
