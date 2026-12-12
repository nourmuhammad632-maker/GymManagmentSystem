using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repsoitories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositeries
{
    public class SessionRepository : ISessionRepository
    {
        private readonly GymContextDb _dbContext;

        public SessionRepository(GymContextDb dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Session, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Sessions.AnyAsync(predicate, ct);

        }
    }
}
