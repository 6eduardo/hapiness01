using Happiness.Enums;
using System.ComponentModel.DataAnnotations;

namespace Happiness.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public double Value { get; set; }
        public bool IsApproved { get; set; }
        
        //
        public Order? Order { get; set; }
    }
}
