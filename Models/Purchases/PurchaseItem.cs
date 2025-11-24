using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Happiness.Models.Purchases
{
    public class PurchaseItem
    {
        [Key, Column(Order = 0)]
        public int PurchaseId { get; set; }
        public Purchase? Purchase { get; set; }

        [Key, Column(Order = 1)]
        public int ProductId { get; set; }
        public Products.Product? Product { get; set; }

        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

}
