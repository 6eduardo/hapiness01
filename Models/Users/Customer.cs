using Happiness.Models.Orders;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Happiness.Models.Users
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }

        public string Address { get; set; } = string.Empty;
        public string GeoLocation { get; set; } = string.Empty;

        //Relationship
        public ICollection<Cart>? Carts { get; set; }
        public ICollection<Order>? Orders { get; set; }
    }
}
