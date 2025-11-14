using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace VirtualAccountPortal.Infrastructure.Services.Persistence.GenericRepository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected AppDbContext _context;
        protected DbSet<T> dbSet;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            dbSet = _context.Set<T>();
        }

        public async Task<bool> Add(T entity)
        {
            await dbSet.AddAsync(entity);
            return true;
        }

        public async Task AddRange(List<T> entities)
        {
            await dbSet.AddRangeAsync(entities);
        }

        public IEnumerable<T> Find(Expression<Func<T, bool>> expression)
        {
            return dbSet.Where(expression);
        }

        public async Task<IQueryable<T>> GetAll()
        {
            return await Task.FromResult(dbSet);
        }

        public async Task<List<T>> GetAll(Expression<Func<T, bool>> where)
        {
            return await dbSet.Where(where).ToListAsync();
        }

        public async Task<T?> Get(Expression<Func<T, bool>> expression)
        {
            return await dbSet.Where(expression).FirstOrDefaultAsync();
        }

        public async Task<T?> GetById(Guid id)
        {
            return await dbSet.FindAsync(id);
        }

        public async Task<bool> Remove(Guid id)
        {
            var t = await dbSet.FindAsync(id);

            if (t != null)
            {
                dbSet.Remove(t);
                return true;
            }
            else
                return false;
        }

        public async Task<bool> Upsert(T entity)
        {
            try
            {
                //dbSet.Attach(entity);
                //dbSet.Update(entity);

                if (entity != null)
                {
                    _context.Entry(entity).State = EntityState.Detached;
                    dbSet.Update(entity);
                }
            }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        }
    }
}