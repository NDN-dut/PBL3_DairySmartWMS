using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DairySmartWMS.Models
{
    [Table("OUT_SO_HEADER")]
    public class SoHeader
    {
        [Key]
        public int SO_ID { get; set; }

        public int CustomerID { get; set; }
        [ForeignKey("CustomerID")]
        public virtual Partner Customer { get; set; }

        public DateTime OrderDate { get; set; }

        [StringLength(20)]
        public string Status { get; set; }
    }
}
