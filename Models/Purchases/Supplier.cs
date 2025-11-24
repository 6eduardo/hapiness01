using System.ComponentModel.DataAnnotations;

namespace Happiness.Models.Purchases
{
    public class Supplier
    {
        public int SupplierId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        //Relationship
        public int RestaurantId { get; set; }
        public Restaurant.Restaurant? Restaurant { get; set; }

        public ICollection<Purchase>? Purchases { get; set; }
    }
}
