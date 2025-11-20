using Happiness.Enums;
using System.ComponentModel.DataAnnotations;

namespace Happiness.Models
{
    public class Order
    {
        [Key]
        public int OrderId  { get; set; }
        public DateTime OrderDate { get; set; }
        public int Total { get; set; }
        public OrderStatus Status { get; set; }
        public string AddressDelivery { get; set; } = string.Empty;

        //Relationship
        public int UserId { get; set; }
        public User? User { get; set; }
        //
        public ICollection<ItemOrder>? GetItemOrder {  get; set; }
        //
        public Delivery? Delivery { get; set; }
        //
        public int PaymentId { get; set; }
        public Payment? Payment { get; set; }
    }
}
