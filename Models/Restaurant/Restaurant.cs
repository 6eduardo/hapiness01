using Happiness.Models.Menu;
using Happiness.Models.Orders;
using System.ComponentModel.DataAnnotations;

namespace Happiness.Models.Restaurant
{
    public class Restaurant
    {
        [Key]
        public int RestaurantId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string LogoUrl { get; set; } = string.Empty;
        public bool Status { get; set; }

        //Relationship
        public int UserID { get; set; }
        public Users.User? User { get; set; }

        public ICollection<Products.Product>? Products { get; set; }

        public ICollection<MenuItem>? MenuItems { get; set; }

        public ICollection<Warehouse>? WareHouse { get; set; }

        public ICollection<Purchases.Supplier>? Suppliers { get; set; }

        public ICollection<Purchases.Purchase>? Purchases { get; set; }

        public ICollection<Cart>? Carts { get; set; }

        public ICollection<Orders.Order>? Orders { get; set; }
    }
}
