using System.ComponentModel.DataAnnotations;

namespace Happiness.Models.Purchases
{
    public class Purchase
    {
        public int PurchaseId { get; set; }
        public decimal Total { get; set; }

        //Relationship
        public int RestaurantId { get; set; }
        public Restaurant.Restaurant? Restaurant { get; set; }
    }
}
