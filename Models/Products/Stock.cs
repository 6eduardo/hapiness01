using System.ComponentModel.DataAnnotations;

namespace Happiness.Models.Products
{
    public class Stock
    {
        [Key]
        public int StockId { get; set; }

        public int ProductId { get; set; }
        public ProductStock? Product { get; set; }

        public int WarehouseId { get; set; }
        public Restaurant.Warehouse? Warehouse { get; set; }

        public decimal CurrentQuantity { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
