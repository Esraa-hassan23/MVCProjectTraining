using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MVC02.Context;
using MVC02.Entities;
using MVC02.Interfaces;

namespace MVC02.Repository
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseClass
    { 
        protected GymDbContext _dbContext;
        protected DbSet<TEntity> entity;

        public GenericRepository(GymDbContext dbContext){
            _dbContext = dbContext;
            entity = _dbContext.Set<TEntity>();
            }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
           return  await entity.AsNoTracking().ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await entity.FindAsync([id], ct);
        }
        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            _dbContext.Add(entity);
          return  await SaveChangesAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
         return await entity.AnyAsync(predicate, ct);
        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _dbContext.Remove(entity);
           return await SaveChangesAsync(ct);
        }

        public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            return tracking ? (await entity.FirstOrDefaultAsync(predicate, ct)) :
                (await entity.AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        }

       

        public async Task<int> UpdateAsync( CancellationToken ct = default)
        {
         return await SaveChangesAsync(ct);
        }

        private async Task<int> SaveChangesAsync(CancellationToken ct = default!)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);

            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"{ex.Message}");
                return 0;
            }
        }

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken ct = default!)
        {
            return predicate is null ? await entity.CountAsync(ct) : await entity.CountAsync(predicate, ct);
        }
    }
}
