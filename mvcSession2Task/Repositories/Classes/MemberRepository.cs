using Microsoft.EntityFrameworkCore;
using mvcSession2Task.Contexts;
using mvcSession2Task.Entities;
using mvcSession3Task.Repositories.Interfaces;

namespace mvcSession3Task.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().ToListAsync(cancellationToken: ct);
        }
    }
}
