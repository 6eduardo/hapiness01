using System.ComponentModel.DataAnnotations;

namespace Happiness.Models.Users
{
    public enum UserType { AdminGlobal, AdminRestaurant, Customer, DeliveryMan }

    public class User
    {
        [Key]
        public int UserId { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserType? UserType { get; set; }

        //Relationship
        public Restaurant.Restaurant? Restaurant { get; set; }
        public DeliveryMan? DeliveryMan { get; set; }
        public Customer? Customers { get; set; }
        public Admin? Admin { get; set; }

    }
}
