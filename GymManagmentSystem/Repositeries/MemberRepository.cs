using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repsoitories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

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
        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Members.AnyAsync(predicate, ct);
        }

        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Add(member); //object deatached
            return await SaveAllAsync(ct);
        }

        public async Task<Member?> FirstOrDefault(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            return await (tracking ? _dbContext.Members.FirstOrDefaultAsync(predicate, ct) : 
                _dbContext.Members.AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        }

        public async Task<int> UpdateMembersAsync(CancellationToken ct = default)
        {
            return await SaveAllAsync(ct);
        }

        private async Task<int> SaveAllAsync(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<int> DeleteMemberAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Remove(member);
            return await SaveAllAsync(ct);
        }
    }
}
