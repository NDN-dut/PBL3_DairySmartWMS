using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DairySmartWMS.Models
{
    [Table("INB_RECEIPT")]
    public class Receipt
    {
        [Key]
        public int ReceiptID { get; set; }

        public int PO_ID { get; set; }
        [ForeignKey("PO_ID")]
        public virtual PoHeader PoHeader { get; set; }

        public int EmpID { get; set; }
        [ForeignKey("EmpID")]
        public virtual Employee Employee { get; set; }

        public DateTime ReceiptDate { get; set; }

        [StringLength(20)]
        public string QC_Result { get; set; }
    }
}
