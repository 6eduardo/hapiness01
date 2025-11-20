using Happiness.Enums;
using System.ComponentModel.DataAnnotations;

namespace Happiness.Models
{
    public class StockLog
    {
        [Key]
        public int StockLogId { get; set; }
        public int QttChanged { get; set; }
        public StockMethod Method { get; set; }
        public DateTime Date {  get; set; }

        //Relationship
        public Product? Product { get; set; }
    }
}
