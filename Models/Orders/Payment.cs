using System.ComponentModel.DataAnnotations;

namespace Happiness.Models.Orders
{
    public enum PaymentMethod { Card, Cash, Transfer }
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }
        public decimal Value { get; set; }
        public PaymentMethod Method { get; set; }
        public bool Status { get; set; }

        //Relationship
        public int OrderId { get; set; }
        public Order? Order { get; set; }
    }
}
