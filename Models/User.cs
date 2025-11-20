using Happiness.Enums;
using System.ComponentModel.DataAnnotations;


namespace Happiness.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public TypeUser Type { get; set; }
        public bool IsOn { get; set; }

        //Relationship
        public ICollection<Cart>? GetCarts { get; set; }
        //
        public ICollection<ItemCart>? GetItemCart { get; set; }
        //
        public ICollection<Order>? GetOrder { get; set; }
        //
        public ICollection<Delivery>? GetDelivery { get; set; }
    }
}
