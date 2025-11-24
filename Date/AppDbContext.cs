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
        public DbSet<PurchaseItem> PurchaseItems { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        
        //USERS
        public DbSet<User> Users { get; set; }
        public DbSet<DeliveryMan> DeliveryMans { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Admin> Admins {  get; set; }

        //RESTAURANT
        public DbSet<Restaurant> Restaurants {get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Chave composta para OrderItem
            modelBuilder.Entity<OrderItem>()
                .HasKey(oi => new { oi.OrderId, oi.MenuItemId });

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.MenuItem)
                .WithMany()
                .HasForeignKey(oi => oi.MenuItemId);

            // Configura 1:1 Admin ↔ User
            modelBuilder.Entity<Admin>()
                .HasOne(a => a.User)
                .WithOne(u => u.Admin)
                .HasForeignKey<Admin>(a => a.UserId);

            // Chave composta para PurchaseItem
            modelBuilder.Entity<PurchaseItem>()
                .HasKey(pi => new { pi.PurchaseId, pi.ProductId });

            modelBuilder.Entity<PurchaseItem>()
                .HasOne(pi => pi.Purchase)
                .WithMany(p => p.Purchases)
                .HasForeignKey(pi => pi.PurchaseId);

            modelBuilder.Entity<PurchaseItem>()
                .HasOne(pi => pi.Product)
                .WithMany(p => p.Purchases)
                .HasForeignKey(pi => pi.ProductId);
            // Purchases ↔ Supplier
            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.Supplier)
                .WithMany(s => s.Purchases)
                .HasForeignKey(p => p.SupplierId)
                .OnDelete(DeleteBehavior.Restrict); 

            // Purchases ↔ Restaurant
            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.Restaurant)
                .WithMany(r => r.Purchases)
                .HasForeignKey(p => p.RestaurantId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Cart>()
                .HasOne(c => c.Customer)
                .WithMany(cust => cust.Carts)
                .HasForeignKey(c => c.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Cart>()
                .HasOne(c => c.Restaurant)
                .WithMany(r => r.Carts) 
                .HasForeignKey(c => c.RestaurantId)
                .OnDelete(DeleteBehavior.Restrict);
                 modelBuilder.Entity<OrderItem>()
                .HasKey(oi => new { oi.OrderId, oi.MenuItemId });

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.MenuItem)
                .WithMany()
                .HasForeignKey(oi => oi.MenuItemId);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustOmerId)
                .OnDelete(DeleteBehavior.Restrict);
            // Customer → Orders
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustOmerId)
                .OnDelete(DeleteBehavior.Restrict);

            // DeliveryMan → Orders
            modelBuilder.Entity<Order>()
                .HasOne(o => o.DeliveryMan)
                .WithMany(d => d.Orders)
                .HasForeignKey(o => o.DeliveryManId)
                .OnDelete(DeleteBehavior.Restrict); 

            // Restaurante → Orders 
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Restaurant)
                .WithMany(r => r.Orders)
                .HasForeignKey(o => o.RestaurantId)
                .OnDelete(DeleteBehavior.Restrict);
            // Produto → Restaurante
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Restaurant)
                .WithMany(r => r.Products)
                .HasForeignKey(p => p.RestaurantId)
                .OnDelete(DeleteBehavior.Restrict);

            // Pedido → Restaurante
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Restaurant)
                .WithMany(r => r.Orders)
                .HasForeignKey(o => o.RestaurantId)
                .OnDelete(DeleteBehavior.Restrict);

            // MenuItem → Restaurante
            modelBuilder.Entity<MenuItem>()
                .HasOne(m => m.Restaurant)
                .WithMany(r => r.MenuItems)
                .HasForeignKey(m => m.RestaurantId)
                .OnDelete(DeleteBehavior.Restrict);

            // Warehouse → Restaurante
            modelBuilder.Entity<Warehouse>()
                .HasOne(w => w.Restaurant)
                .WithMany(r => r.WareHouse)
                .HasForeignKey(w => w.RestaurantId)
                .OnDelete(DeleteBehavior.Restrict);

            // Purchase → Restaurante
            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.Restaurant)
                .WithMany(r => r.Purchases)
                .HasForeignKey(p => p.RestaurantId)
                .OnDelete(DeleteBehavior.Restrict);


        }



    }
}
