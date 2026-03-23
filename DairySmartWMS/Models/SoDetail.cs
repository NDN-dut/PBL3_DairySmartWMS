using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace DairySmartWMS.Models
{
    [Table("OUT_SO_DETAIL")]
    [PrimaryKey(nameof(SO_ID), nameof(ProductID))]
    public class SoDetail
    {
        public int SO_ID { get; set; }
        [ForeignKey("SO_ID")]
        public virtual SoHeader SoHeader { get; set; }

        public int ProductID { get; set; }
        [ForeignKey("ProductID")]
        public virtual Product Product { get; set; }

        public int QtyOrdered { get; set; }
    }
}
