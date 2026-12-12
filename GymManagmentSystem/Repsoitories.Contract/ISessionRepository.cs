using GymManagmentSystem.Entities;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repsoitories.Contract
{
    public interface ISessionRepository
    {
        Task<bool> AnyAsync(Expression<Func<Session, bool>> predicate, CancellationToken ct = default);
    }
}
