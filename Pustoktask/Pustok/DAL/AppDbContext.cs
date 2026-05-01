using Microsoft.EntityFrameworkCore;
using Pustok.Models;
using Pustok.Models.Base;

namespace Pustok.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Product> Products { get; set; }
        public DbSet<Image> Images { get; set; }
        public DbSet<Brand> Brands { get; set; }
    }
}
