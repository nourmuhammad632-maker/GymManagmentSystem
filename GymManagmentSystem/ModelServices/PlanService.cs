using GymManagmentSystem.Repositeries;
using GymManagmentSystem.Repsoitories.Contract;
using GymManagmentSystem.Service.Contract;
using GymManagmentSystem.ViewModels.NewFolder;
using GymManagmentSystem.ViewModels.PlanViewModels;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GymManagmentSystem.ModelServices
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanRepository planRepository,IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        public async Task<IEnumerable<PlanViewModel>> GetALLPlansAsync(CancellationToken ct=default)
        {
            var plans = await _planRepository.GetAllAsync(ct:ct);
            var plansViewModels = plans.Select(p => new PlanViewModel()
            {
                Id = p.
                Id,
                Name = p.Name,
                Price = p.Price,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            });
            return plansViewModels;
        }

        public async  Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct)
        {

            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                return null;
            }
           
            if(await HasCurrentMemberActiveAync(id, ct))
            {
                return null;
            }

            var planToUpdate = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays
            };
            return planToUpdate;
        }

        public async Task<bool> TogglActivtionASync(int planId, CancellationToken ct = default)
        {
           var plan=await _planRepository.GetByIdAsync(planId, ct);
            if (plan is null ||( plan.IsActive)&&await HasCurrentMemberActiveAync(planId,ct)) 
                return false;
                plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            return await _planRepository.UpdatedAsync(ct) > 0;
        }

        public async  Task<bool> UpdatePlanASync(int id, UpdatePlanViewModel UpdatedPlan, CancellationToken ct)
        {
            
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                return false;
            }
           

            if (await HasCurrentMemberActiveAync(id,ct))
           return false;


                plan.Price = UpdatedPlan.Price;
                plan.Description = UpdatedPlan.Description;
                plan.DurationDays = UpdatedPlan.DurationDays;
                plan.UpdatedAt = DateTime.Now;
                var result = await _planRepository.UpdatedAsync(ct) > 0;
        return result; 
        }

       

        #region Private Method
        private async Task<bool> HasCurrentMemberActiveAync(int planId,CancellationToken ct)
        {
            var hasActiveMemberships = await _membershipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct);
            return hasActiveMemberships;
        }

        #endregion

    }
}
