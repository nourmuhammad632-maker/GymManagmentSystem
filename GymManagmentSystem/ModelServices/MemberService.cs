using AutoMapper;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repsoitories.Contract;
using GymManagmentSystem.Service.Contract;
using GymManagmentSystem.ViewModels.MemberViewModels;

namespace GymManagmentSystem.ModelServices
{
    public class MemberService : IMemberService
    {
        // talk to repository ,and it depend on abstraction so in constructor it call the interface
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository,IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllMembersAsync(ct);
            //return members.Select(m => new MemberViewModel()
            //{
            //    Id = m.Id,
            //    Email = m.Email,
            //    Name = m.Name,
            //    Phone=m.Phone,
            //    Gender=m.Gender.ToString()
            //});
            return _mapper.Map<IEnumerable<MemberViewModel>>(members);
        }

        public async Task<MemberDetailsModel> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var members = await _memberRepository.GetMemberByIdWithCurrentOrUpComingMemberShipAsync(id,now, ct);
            if (members is null) return null;
            //var membersDetailsToReturn = new MemberDetailsModel()
            //{
            //    Name = members.Name,
            //    Email = members.Email,
            //    Phone = members.Phone,
            //    Gender = members.Gender.ToString(),
            //    DateOfBirth = members.DateOfBith.ToShortDateString(),
            //    Address = $"{members.Adress.BuildingNumber}-{members.Adress.Street}-{members.Adress.City}",
            //    PlanName = members.MemberSubscriptions.FirstOrDefault()?.Plan?.Name,
            //    MemberShipStartDate = members.MemberSubscriptions.FirstOrDefault()?.StartDate.ToShortDateString(),
            //    MemberShipEndDate = members.MemberSubscriptions.FirstOrDefault()?.EndDate.ToShortDateString(),
            //    MemberShipStatus = members.MemberSubscriptions.FirstOrDefault()?.Status

            //};
            return _mapper.Map<Member, MemberDetailsModel>(members);
        }
    }
}
