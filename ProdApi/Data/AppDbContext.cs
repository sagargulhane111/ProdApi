using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ProdApi.Models;

namespace ProdApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
        {
            
        }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = ".Net App", Price = 0.00M },
            new Product { Id = 2, Name = "MySql App", Price = 14.99M }
        );
        }
    }
}
