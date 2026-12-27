using mvcSession2Task.Entities;

namespace mvcSession3Task.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);

    }
}
