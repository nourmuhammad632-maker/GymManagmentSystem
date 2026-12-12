using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repsoitories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositeries
{
    public class MemberShipRepository : GenericRepository<MemberShip>,IMembershipRepository
    {
     

        public MemberShipRepository(GymContextDb dbContext):base(dbContext) {
        
           
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct)
        {
            return await _dbContext.MemberShips.AnyAsync(predicate, ct);


        }

        public async Task<IEnumerable<MemberShip>> GetAllMembershipsWithPlanAndMemberAsync(CancellationToken ct = default)
        {
            return await _dbContext.MemberShips.Include(ms=>ms.Member).Include(ms=>ms.Plan)
                .OrderBy(ms=>ms.StartDate)
                .ToListAsync()
                ;


        }

        public async Task<DateTime?> GetLatestMembershipEndDate(int memberId, CancellationToken ct = default)
        {

            return await _dbContext.MemberShips.Where(ms => ms.MemberId == memberId &&
                                    ms.EndDate > DateTime.Now)
                            .MaxAsync(ms =>(DateTime?) ms.EndDate);
                }
    }
}
