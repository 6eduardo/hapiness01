using System.ComponentModel.DataAnnotations;

namespace Happiness.Models
{
    public class Cart
    {
        [Key]
        public int CartId { get; set; }
        public DateTime CreatedDate { get; set; }


        //Relationship
        public int UserId { get; set; }
        public User? User { get; set; }
        //
        public int ItemCartId { get; set; }
        public ICollection<ItemCart>? GetItemCart {  get; set; }
    }
}
