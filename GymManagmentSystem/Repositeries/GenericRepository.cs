using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repsoitories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositeries
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        protected readonly GymContextDb _dbContext;
        protected readonly DbSet<TEntity> _Set;

        public GenericRepository(GymContextDb dbContext)
        {
            _dbContext = dbContext;
            _Set = _dbContext.Set<TEntity>();
        }
        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);
        }
        public async Task<int> AddAsync(TEntity tentity, CancellationToken ct = default)
        {
            _Set.Add(tentity);
            return await SaveChangesAsync(ct);

        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
            return await _Set.AnyAsync(predicate, ct);
        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _Set.Remove(entity);
            return await SaveChangesAsync(ct);
        }

        public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            return await (tracking ? _Set.FirstOrDefaultAsync(predicate, ct) : _Set.AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        }



        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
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
