using System.ComponentModel.DataAnnotations;

namespace Happiness.Models.Users
{
    public class Admin
    {
        public int AdminId { get; set; }
        public User? User { get; set; }

        public string Cargo { get; set; }
        public DateTime DataCriacao { get; set; } = DateTime.Now;

        
    }

}
