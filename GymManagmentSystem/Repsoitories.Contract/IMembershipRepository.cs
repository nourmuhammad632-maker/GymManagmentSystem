using GymManagmentSystem.Entities;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repsoitories.Contract
{
    public interface IMembershipRepository
    {

        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct );


    }
}
