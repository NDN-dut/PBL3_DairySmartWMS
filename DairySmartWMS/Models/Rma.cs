using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DairySmartWMS.Models
{
    [Table("OUT_RMA")]
    public class Rma
    {
        [Key]
        public int RMA_ID { get; set; }

        public int Original_SO_ID { get; set; }

        public int ProductID { get; set; }
        [ForeignKey("ProductID")]
        public virtual Product Product { get; set; }

        public int Qty { get; set; }

        [StringLength(255)]
        public string Reason { get; set; }

        [StringLength(50)]
        public string Action { get; set; }

        public DateTime CreateDate { get; set; }
    }
}
