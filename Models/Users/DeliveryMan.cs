using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Happiness.Models.Orders;

namespace Happiness.Models.Users
{
    public class DeliveryMan
    {
        [Key]
        public int DeliveryManId { get; set; }

        // Foreign Key para User
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public User? User { get; set; }

        public string Vehicle { get; set; } = string.Empty;
        public string Documents { get; set; } = string.Empty;
        public bool AvailabilityStatus { get; set; }
        public decimal Commission { get; set; }

        //Relacionamento com Orders
        public ICollection<Order>? Orders { get; set; }
    }
}
