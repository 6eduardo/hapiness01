using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Happiness.Models.Users
{
    public class Admin
    {
        [Key]
        public int AdminId { get; set; }

        // Foreign Key para User
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public User? User { get; set; }

        public string Cargo { get; set; } = string.Empty;
        public DateTime DataCriacao { get; set; } = DateTime.Now;
    }
}
