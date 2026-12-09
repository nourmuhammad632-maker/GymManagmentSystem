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
        private readonly IMembershipRepository _membershipRepository;

        public MemberService(IMemberRepository memberRepository,IMapper mapper,IMembershipRepository membershipRepository)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _membershipRepository = membershipRepository;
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


        public async Task<bool> CreateMemberAsync(CreateViewModel model, CancellationToken ct = default)
        {
            //validate on age must be over 16
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-16);
            
            if (!isOldEnough)
                return false;
            if (await _memberRepository.AnyAsync(m => m.Email == model.Email))
                return false;
            if(await _memberRepository.AnyAsync(m=>m.Phone==model.Phone))
                return false;

            var member = _mapper.Map<Member>(model);
            var result=await _memberRepository.AddAsync(member,ct);
            return result > 0;


        }

        public async Task<UpdateMemberViewModel?> GetMemebrToUpdate(int id, CancellationToken ct = default)
        {

            var member = await _memberRepository.FirstOrDefault(m => m.Id == id,ct:ct);
            if(member is  null) 
                return null;
            else
                return
                    _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefault(m => m.Id == id, tracking: true, ct);
            if (member is null)
                return false;
            if (await _memberRepository.AnyAsync(m => m.Email == model.Email && m.Id != id))
                return false;
            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != id))
                return false;
            _mapper.Map(model, member);

            var result = await _memberRepository.UpdateMembersAsync(ct);
            return (result > 0);
        }

        public async Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefault(m => m.Id == id, tracking: true, ct);
            if(member is null) return false;
           
            if (await _membershipRepository.AnyAsync(m => m.MemberId == id && m.EndDate > DateTime.Now, ct))
            return false;

            var result=await _memberRepository.DeleteMemberAsync(member,ct);
            return result > 0;
        } 
    }
}
