using GymManagmentSystem.ViewModels.MemberShipViewModels;

namespace GymManagmentSystem.Service.Contract
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetAllMembershipAsync(CancellationToken ct = default);
        Task<IEnumerable<PlanSelectListViewModel>> GetAllPlansForDropDawnAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetAllMembersForDropDawnAsync(CancellationToken ct = default);
        Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default);
        Task<bool> CancelMemberShipAsync(int id, CancellationToken ct = default);
    }
}
