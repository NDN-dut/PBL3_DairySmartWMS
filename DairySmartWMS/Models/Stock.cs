using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DairySmartWMS.Models
{
    [Table("INV_STOCK")]
    public class Stock
    {
        [Key]
        public int StockID { get; set; }

        public int LocID { get; set; }
        [ForeignKey("LocID")]
        public virtual Location Location { get; set; }

        public int BatchID { get; set; }
        [ForeignKey("BatchID")]
        public virtual Batch Batch { get; set; }

        public int QtyOnHand { get; set; }
        public int QtyAllocated { get; set; }
    }
}
