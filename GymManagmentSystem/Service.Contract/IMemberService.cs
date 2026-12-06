using GymManagmentSystem.ViewModels.MemberViewModels;

namespace GymManagmentSystem.Service.Contract
{
    public interface IMemberService
    {
        //Get All members with id,phone,fender,email
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default);
        //get members details if members exists
        Task<MemberDetailsModel> GetMemberDetailsAsync(int id, CancellationToken ct = default);
    }
}
