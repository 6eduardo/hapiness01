using System.ComponentModel.DataAnnotations;

namespace Happiness.Models.Restaurant
{
    public class Warehouse
    {
        [Key]
        public int WarehouseId { get; set; }
        
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;

        //Relantionship
        public int RestaurantId { get; set; }
        public Restaurant? Restaurant { get; set; }
    }
}
