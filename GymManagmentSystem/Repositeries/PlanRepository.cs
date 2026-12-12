using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repsoitories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositeries
{
    public class PlanRepository:IPlanRepository
    {
        private readonly GymContextDb _dbContext;

        //private GymContextDb dbContext = new GymContextDb();
        public PlanRepository(GymContextDb dbContext)
        {
            _dbContext = dbContext;
        }

        public  async Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan,bool>>?expression=default,CancellationToken ct = default) 
        {
            IQueryable<Plan> query = _dbContext.Plans.AsNoTracking();
            if(expression is not null)
            {
                query=query.Where(expression);//select all plan wher is active
            }

            var plans = await query.ToListAsync(ct);//select all from plans

            return plans;
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync([id], ct);
        }

        public  async Task<int> UpdatedAsync(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync();
                    }
            catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;

            }
        }
    }
}
