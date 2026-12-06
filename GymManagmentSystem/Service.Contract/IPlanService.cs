using GymManagmentSystem.ViewModels.NewFolder;
using GymManagmentSystem.ViewModels.PlanViewModels;

namespace GymManagmentSystem.Service.Contract
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetALLPlansAsync(CancellationToken ct);
        Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct );
        Task<bool>UpdatePlanASync(int id ,UpdatePlanViewModel UpdatedPlan,CancellationToken ct);
        Task <bool >TogglActivtionASync(int planId ,CancellationToken ct=default);
    }
}
