using Microsoft.EntityFrameworkCore;
using MobileAuthWeb.Models.Entities;

namespace MobileAuthWeb.Data
{
    public class AppDbContext:DbContext

    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }
    }
}
