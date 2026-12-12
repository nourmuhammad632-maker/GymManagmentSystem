using AutoMapper;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repsoitories.Contract;
using GymManagmentSystem.Service.Contract;
using GymManagmentSystem.ViewModels.MemberShipViewModels;

namespace GymManagmentSystem.ModelServices
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepository _planRepository;
        private readonly IMapper _mapper;

        public MemberShipService(IMembershipRepository membershipRepository,IMemberRepository memberRepository,IPlanRepository planRepository,IMapper mapper)
        {
            _membershipRepository = membershipRepository;
            _memberRepository = memberRepository;
            _planRepository = planRepository;
            _mapper = mapper;
        }

       
        public async Task<IEnumerable<MemberShipViewModel>> GetAllMembershipAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetAllMembershipsWithPlanAndMemberAsync(ct);
            return _mapper.Map<IEnumerable<MemberShipViewModel>>(memberships);
            
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetAllPlansForDropDawnAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(p => p.IsActive == true, ct);
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetAllMembersForDropDawnAsync(CancellationToken ct = default)
        {
            var members= await _memberRepository.GetAllAsync(ct);
            return _mapper.Map < IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            //buisness:
            //member is exist ,
            if(!await _memberRepository.AnyAsync(m=>m.Id==model.MemberId))
                return false;
            //plan is exist and active
            var plan = await _planRepository.GetByIdAsync(model.PlanId, ct);
            if (plan is null || !plan.IsActive)
                return false;
            // check start date
            if(model.StartDate.Date<DateTime.Today)
                return false;
            //check latest end date =>queue subscription pattern
            var latestEndDate = await _membershipRepository.GetLatestMembershipEndDate(model.MemberId, ct);
            if (latestEndDate.HasValue && model.StartDate < latestEndDate)
            {
                model.StartDate=latestEndDate.Value;
            }
            //create membership:addasync
            var membersipToCreate = new MemberShip()
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = model.StartDate,
                EndDate = model.StartDate.AddDays(plan.DurationDays)
            };
            return await _membershipRepository.AddAsync(membersipToCreate,ct)>0;
        }

        public async Task<bool> CancelMemberShipAsync(int id, CancellationToken ct = default)
        {
            //get memberdhip by id 
            var membership = await _membershipRepository.FirstOrDefaultAsync(ms => ms.Id == id && ms.EndDate > DateTime.UtcNow,tracking:true,ct:ct);
            if (membership is null) return false;
            //upcoming==>delete membership
            if (membership.StartDate > DateTime.UtcNow)
               return await _membershipRepository.DeleteAsync(membership, ct)>0;
            else
            {//active --> update endate==datetime.now,updatedat,update method==> save changes
                membership.EndDate=DateTime.UtcNow;
                membership.UpdatedAt=DateTime.UtcNow;
                return await _membershipRepository.UpdateAsync(ct) > 0;
            }

            
        }
    }
}
