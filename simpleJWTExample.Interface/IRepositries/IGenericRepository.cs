using System.Linq.Expressions;

namespace simpleJWTExample.Interface.IRepositries
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T> GetUserAsync(string username);
        Task AddUserAsync(T Entity);
        Task SaveChangesAsync();
        Task<IList<T>> FindAsync(Expression<Func<T, bool>> predicate);
    }
}
