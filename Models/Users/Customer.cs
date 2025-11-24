using System.ComponentModel.DataAnnotations;

namespace Happiness.Models.Users
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }
        public User? User { get; set; }

        public string Address { get; set; } = string.Empty;
        public string GeoLocation { get; set; } = string.Empty;
        
        
        
    }
}
