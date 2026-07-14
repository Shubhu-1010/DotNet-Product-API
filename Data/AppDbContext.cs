using Microsoft.EntityFrameworkCore;
using CRNProductApi.Models;

namespace CRNProductApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        public DbSet<Item> Items { get; set; }

        // Refresh Token Table
        public DbSet<RefreshToken> RefreshTokens { get; set; }
    
    }
}