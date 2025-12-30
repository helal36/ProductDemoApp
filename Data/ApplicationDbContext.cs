using Microsoft.EntityFrameworkCore;
using ProductDemoApp.Models;

namespace ProductDemoApp.Data
{
    // The EF Core context for data access (Spring: EntityManager or JpaRepository backend)
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; } // Table for products

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {}
    }
}