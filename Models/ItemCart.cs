using System.ComponentModel.DataAnnotations;

namespace Happiness.Models
{
    public class ItemCart
    {
        [Key]
        public int ItemCartId { get; set; }
        public int Qtt {  get; set; }
        public double UnitPrice { get; set; }

        //Relationship
        public Cart? Cart { get; set; }
        //
        public Product? Product { get; set; }
        //
        public Order? Order {  get; set; }

    }
}
