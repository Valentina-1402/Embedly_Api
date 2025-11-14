using System.Linq.Expressions;

namespace VirtualAccountPortal.Infrastructure.Services.Persistence.GenericRepository
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> GetById(Guid id);

        Task<T?> Get(Expression<Func<T, bool>> expression);

        Task<IQueryable<T>> GetAll();

        Task<List<T>> GetAll(Expression<Func<T, bool>> where);

        IEnumerable<T> Find(Expression<Func<T, bool>> expression);

        Task<bool> Add(T entity);
        Task AddRange(List<T> entities);

        Task<bool> Remove(Guid id);

        Task<bool> Upsert(T entity);
    }
}