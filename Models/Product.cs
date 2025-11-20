using System.ComponentModel.DataAnnotations;

namespace Happiness.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int CurrentStock { get; set; }

        //Relationship
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        //
        public ICollection<ItemCart>? ItemCarts { get; set; }
        //
        public int StockLogId { get; set; }
        public ICollection<StockLog>? StockLogs { get; set; }



}
}
