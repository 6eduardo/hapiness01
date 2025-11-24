using Happiness.Models.Menu;
using System.ComponentModel.DataAnnotations;

namespace Happiness.Models.Products
{
    public class ProductStock
    {
        [Key]
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public ProductCategory Category { get; set; }
        public string Unit { get; set; } = string.Empty;
        public ProductType Type { get; set; }
        public decimal CostPrice { get; set; }
        public bool Status { get; set; }
        public DateTime ExpirationDate { get; set; }

        //Relationship
        public int RestaurantId { get; set; }
        public Restaurant.Restaurant? Restaurant { get; set; }

        public RecipeItem? RecipeItem { get; set; }
    }
}
