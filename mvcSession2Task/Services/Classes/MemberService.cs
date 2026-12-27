using AutoMapper;
using mvcSession2Task.Entities;
using mvcSession3Task.Repositories.Interfaces;
using mvcSession3Task.Services.Interfaces;
using mvcSession3Task.ViewModels.Members;

namespace mvcSession3Task.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository, IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var Members = await _memberRepository.GetAllAsync(ct);

            // Mapping
            return _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(Members);

        }
    }
}
