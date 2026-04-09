using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DairySmartWMS.Models
{
    [Table("INB_PO_HEADER")]
    public class PoHeader
    {
        [Key]
        public int PO_ID { get; set; }

        public int PartnerID { get; set; }
        [ForeignKey("PartnerID")]
        public virtual Partner Partner { get; set; }

        public DateTime OrderDate { get; set; }

        [StringLength(20)]
        public string Status { get; set; }
       
        public virtual ICollection<PoDetail> PoDetails { get; set; } = new List<PoDetail>();// trỏ ngược mối quan hệ 1-n
    }
}
