using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repsoitories.Contract;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Repositeries
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymContextDb _dbContext;

        public MemberRepository(GymContextDb dbContext)
        {
            _dbContext = dbContext;
        } 

        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().ToListAsync();
        }

        public async Task<Member?> GetMemberByIdWithCurrentOrUpComingMemberShipAsync(int id, DateTime now,CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                 .Include(m => m.MemberSubscriptions
                 .Where(ms => ms.EndDate > DateTime.Now)
                 .OrderBy(ms => ms.StartDate)
                 .Take(1))
                 .ThenInclude(ms => ms.Plan)
                 .FirstOrDefaultAsync(m => m.Id == id, ct);
        }
    }
}
