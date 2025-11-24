using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Happiness.Models.Menu
{
    public class RecipeItem
    {
        [Key]
        public int RecipeItemID { get; set; }
        public decimal QuantityUsed { get; set; }
        
        //Relationship
        public int MenuItemId { get; set; }
        public MenuItem? MenuItem { get; set; }

        public int ProductId { get; set; }
        public Products.ProductStock? Product { get; set; }

    }
}
