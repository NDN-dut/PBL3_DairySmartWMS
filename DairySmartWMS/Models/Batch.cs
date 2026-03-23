using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DairySmartWMS.Models
{
    [Table("INV_BATCH")]
    public class Batch
    {
        [Key]
        public int BatchID { get; set; }

        public int ProductID { get; set; }
        [ForeignKey("ProductID")]
        public virtual Product Product { get; set; }

        [Required, StringLength(100)]
        public string BatchNo { get; set; }

        public DateTime MfgDate { get; set; }
        public DateTime ExpDate { get; set; }

        public int SupplierID { get; set; }
        [ForeignKey("SupplierID")]
        public virtual Partner Supplier { get; set; }
    }
}
