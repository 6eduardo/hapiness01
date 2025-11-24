using Happiness.Models;
using Happiness.Models.Menu;
using Happiness.Models.Orders;
using Happiness.Models.Products;
using Happiness.Models.Purchases;
using Happiness.Models.Restaurant;
using Happiness.Models.Users;
using Microsoft.EntityFrameworkCore;

namespace Happiness.Date
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
           : base(options)
        {
        }
        //MENU
        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<RecipeItem> RecipeItems { get; set; }

        //ORDERS
        public DbSet<Order> Orders { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Payment> Payments { get; set; }

        //PRODUCTS
        public DbSet<Product> Products { get; set; }
        public DbSet<Stock> Stocks { get; set; }
        
        //PURCHASE
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<PurchaseItem> PurchasesItems { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        
        //USERS
        public DbSet<User> Users { get; set; }
        public DbSet<DeliveryMan> DeliverYMans { get; set; }
        public DbSet<Customer> Customers { get; set; }

        //RESTAURANT
        public DbSet<Restaurant> Restaurants {get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
    }
}
