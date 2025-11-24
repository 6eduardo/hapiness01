using Happiness.Models.Users;
using System.ComponentModel.DataAnnotations;

namespace Happiness.Models.Orders
{
    public class Cart
    {
        public int CartId { get; set; }

        public int UserId { get; set; }
        public Users.User? User { get; set; }
        public string Status { get; set; } = string.Empty;

        //Relationship
        public int RestaurantId { get; set; }
        public Restaurant.Restaurant? Restaurant { get; set; }

        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
    }

}
