using System.ComponentModel.DataAnnotations;

namespace Happiness.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;

        //Relationship
        public ICollection<Product>? GetProducts { get; set; }


    }
}
