using System.ComponentModel.DataAnnotations;

namespace Happiness.Models.Purchases
{
    public class Purchase
    {
        [Key]
        public int PurchaseId { get; set; }
        public decimal Total { get; set; }
        public DateTime PurchaseDate { get; set; }

        //Relationship
        public int RestaurantId { get; set; }
        public Restaurant.Restaurant? Restaurant { get; set; }
        public ICollection<PurchaseItem>? Purchases { get; set; }

        public int SupplierId { get; set; }
        public Supplier? Supplier { get; set; }

    }
}
