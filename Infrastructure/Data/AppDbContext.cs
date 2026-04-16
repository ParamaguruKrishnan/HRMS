using Microsoft.EntityFrameworkCore;
using FirstProjectAPI.Domain.Entities;

namespace FirstProjectAPI.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Department> Departments => Set<Department>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Additional configuration if needed
            modelBuilder.Entity<Department>()
                .HasIndex(d => d.Code)
                .IsUnique();
        }
    }
}
