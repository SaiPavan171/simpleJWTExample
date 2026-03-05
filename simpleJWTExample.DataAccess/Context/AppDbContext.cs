using Microsoft.EntityFrameworkCore;
using simpleJWTExample.DataAccess.Entities;

namespace simpleJWTExample.DataAccess.Context
{
    public class AppDbContext :DbContext
    {
        public DbSet<User > Users { get; set; } 
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
        }
    }
}
