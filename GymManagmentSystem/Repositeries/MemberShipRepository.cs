using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repsoitories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositeries
{
    public class MemberShipRepository : IMembershipRepository
    {
        private readonly GymContextDb _dbContext;

        public MemberShipRepository(GymContextDb dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct)
        {
            return await _dbContext.MemberShips.AnyAsync(predicate, ct);


        }
    }
}
