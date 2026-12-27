using mvcSession3Task.ViewModels.Members;

namespace mvcSession3Task.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>>GetAllMembersAsync(CancellationToken ct = default);
    }
}
