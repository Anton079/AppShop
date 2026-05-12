using AppShop.Products.Models;
using AppShop.Users.Models;
using Microsoft.EntityFrameworkCore;

namespace AppShop.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=AppShop.db");
        }
    }
}