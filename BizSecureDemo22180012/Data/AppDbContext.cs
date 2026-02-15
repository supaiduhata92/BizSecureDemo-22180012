using BizSecureDemo22180012.Models;
using Microsoft.EntityFrameworkCore;

namespace BizSecureDemo22180012.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<AppUser> Users => Set<AppUser>();
        public DbSet<Order> Orders => Set<Order>();
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}

