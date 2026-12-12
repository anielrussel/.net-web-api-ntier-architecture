using Microsoft.EntityFrameworkCore;
using NTierArchitecture.Models.Entities;

namespace NTierArchitecture.Infrastructure.DataContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Employee> Employees { get; set; }
    }
}
