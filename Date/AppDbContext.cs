using Happiness.Models;
using Microsoft.EntityFrameworkCore;

namespace Happiness.Date
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
           : base(options)
        {
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<ItemCart> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<ItemOrder> ItemsOrder { get; set; }
        public DbSet<Delivery> Deliveries { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<StockLog> StockLogs { get; set; }
    }
}
