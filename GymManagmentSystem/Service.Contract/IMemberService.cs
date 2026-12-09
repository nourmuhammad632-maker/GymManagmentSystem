using GymManagmentSystem.ViewModels.MemberViewModels;

namespace GymManagmentSystem.Service.Contract
{
    public interface IMemberService
    {
        //Get All members with id,phone,fender,email
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default);
        //get members details if members exists
        Task<MemberDetailsModel> GetMemberDetailsAsync(int id, CancellationToken ct = default);

        Task<bool> CreateMemberAsync(CreateViewModel model, CancellationToken ct = default );

        Task<UpdateMemberViewModel?>GetMemebrToUpdate (int id, CancellationToken ct = default );
        Task<bool>UpdateMemberAsync(int id,UpdateMemberViewModel model, CancellationToken ct = default );
        Task<bool>RemoveMemberAsync(int id, CancellationToken ct = default );
    }
}
