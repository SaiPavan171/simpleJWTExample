using Microsoft.EntityFrameworkCore;
using simpleJWTExample.DataAccess.Context;
using simpleJWTExample.Interface.IRepositries;
using System.Linq.Expressions;

namespace simpleJWTExample.DataAccess.Repositries
{
    public class BaseRepository<T> :IGenericRepository<T> where T :class
    {
        protected readonly AppDbContext _context;
        public BaseRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<T> GetUserAsync(string username)
        {
            return await _context.Set<T>().FindAsync(username);
        }
        public async Task AddUserAsync(T Entity)
        {
            await _context.Set<T>().AddAsync(Entity);
        }
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync(); 
        }
        public async Task<IList<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _context.Set<T>().Where(predicate).ToListAsync();
        }
    }
}
