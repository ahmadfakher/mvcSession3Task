using AutoMapper;
using mvcSession2Task.Entities;
using mvcSession3Task.ViewModels.Members;

namespace mvcSession3Task.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MapMember();
        }

        private void MapMember()
        {
            // From Member to MemberViewModel
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));
        }
    }
}
