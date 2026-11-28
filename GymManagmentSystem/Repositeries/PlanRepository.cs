using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repsoitories.Contract;
using Microsoft.EntityFrameworkCore;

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

        public  async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default) 
        {

            var plans = await _dbContext.Plans.AsNoTracking().ToListAsync(ct);

            return plans;
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync([id], ct);
        }
    }
}
