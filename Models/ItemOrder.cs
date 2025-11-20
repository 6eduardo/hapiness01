using System.ComponentModel.DataAnnotations;

namespace Happiness.Models
{
    public class ItemOrder
    {
        [Key]
        public int ItemOrderId { get; set; }
        public int Qtt {  get; set; }
        public double UnitPrice { get; set; }

        //Relationship
        public Order? Order { get; set; }
        //
        public Product? Product { get; set; }
    }
}
