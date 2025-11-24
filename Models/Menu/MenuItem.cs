using System.ComponentModel.DataAnnotations;

namespace Happiness.Models.Menu
{
    public class MenuItem
    {
        [Key]
        public int MenuItemId { get; set; }

        public string Name { get; set; } = string.Empty;
        public MenuCategory Category { get; set; }
        public decimal SalePrice { get; set; }
        public string Description { get; set; } = string.Empty;
        public string ImgUrl { get; set; } = string.Empty;

        //Relationship
        public int RestaurantId { get; set; }
        public Restaurant.Restaurant? Restaurant {get; set; }
    }
}
