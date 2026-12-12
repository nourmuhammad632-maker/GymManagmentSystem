using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repsoitories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositeries
{
    public class MemberRepository : GenericRepository<Member>,IMemberRepository
    {
       

        public MemberRepository(GymContextDb dbContext):base(dbContext)
        {
          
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
