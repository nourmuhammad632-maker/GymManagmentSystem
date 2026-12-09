using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repsoitories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositeries
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymContextDb _dbContext;
       

        public TrainerRepository(GymContextDb dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Trainers.AsNoTracking().ToListAsync();
        }
        public async Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Trainers.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, ct);
        }
        public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default)
        {
           return await _dbContext.Trainers.AnyAsync(predicate, ct);
        }


        public async Task<int> AddAsync(Trainer trainer, CancellationToken ct = default)
        {
           await _dbContext.Trainers.AddAsync(trainer, ct);

            return await SaveChangesAsync(ct);
        }

       

       

        public async Task<Trainer?> FirstOrDefaultAsync(Expression<Func<Trainer, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            var trainer = tracking ? _dbContext.Trainers : _dbContext.Trainers.AsNoTracking();
            return await trainer.FirstOrDefaultAsync(predicate, ct);
        }

      

     

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveChangesAsync(ct);
        }

        public async Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default)
        {
            _dbContext.Trainers.Remove(trainer);
            return await SaveChangesAsync(ct);

        }

        #region private method for save changes
        private async Task<int> SaveChangesAsync(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            } 
        #endregion
        }
    }
}
