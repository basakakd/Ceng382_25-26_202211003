using Microsoft.EntityFrameworkCore;
using PixelEats.Models;

namespace PixelEats.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<MenuItem> MenuItems { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }

        public DbSet<Log> Logs { get; set; }

        public DbSet<Rating> Ratings { get; set; }

        public DbSet<MenuCustomizationOption> MenuCustomizationOptions { get; set; }

        public DbSet<City> Cities { get; set; }

        public DbSet<District> Districts { get; set; }
    }
}