using Happiness.Enums;
using System.ComponentModel.DataAnnotations;

namespace Happiness.Models
{
    public class Delivery
    {
        [Key]
        public int DeliveryId { get; set; }
        public DeliveryStatus Status { get; set; }
        public string CurrentLocation { get; set; } = string.Empty;
        public DateOnly Date {  get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime {  get; set; }

        //Relationship
        public User? User { get; set; }
        //
        public int OrderId { get; set; }
        public Order? Order { get; set; }

       
    }
}
