using System.ComponentModel.DataAnnotations;

namespace Happiness.Models.Users
{
    public class DeliveryMan
    {
        [Key]
        public int DeliveryManId { get; set; }
        public User? User { get; set; }

        public string Vehicle { get; set; } = string.Empty;
        public string Documents { get; set; } = string.Empty;
        public bool AvailabilityStatus { get; set; }
        public decimal Commission { get; set; }

        //Relationship
        public ICollection<Orders.Order>? Orders { get; set; } 
    }
}
