using GymManagmentSystem.Entities;
using GymManagmentSystem.ViewModels.MemberShipViewModels;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repsoitories.Contract
{
    public interface IMembershipRepository:IGenericRepository<MemberShip>
    {

        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct );
        Task<IEnumerable<MemberShip>> GetAllMembershipsWithPlanAndMemberAsync(CancellationToken ct = default);
        Task<DateTime?> GetLatestMembershipEndDate(int memberId, CancellationToken ct = default);
      

    }
}
