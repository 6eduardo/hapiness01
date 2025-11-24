using System.ComponentModel.DataAnnotations;

namespace Happiness.Models.Orders
{
    public enum OrderStatus { Pending, Preparing, Sent, Delivered, Canceled }
    

    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        public decimal TotalValue { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime OrderDate { get; set; }

        //Relationship
        public Payment? Payment { get; set; }

        public int CustOmerId { get; set; }
        public Users.Customer? Customer { get; set; }

        public int DeliveryManId { get; set; }
        public Users.DeliveryMan? DeliveryMan { get; set; }

        public int RestaurantId { get; set; }
        public Restaurant.Restaurant? Restaurant { get; set; }
        public ICollection<OrderItem>? OrderItems { get; set; }
    }
}