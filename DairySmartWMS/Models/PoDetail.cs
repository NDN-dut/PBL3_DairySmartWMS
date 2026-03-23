using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace DairySmartWMS.Models
{
    [Table("INB_PO_DETAIL")]
    [PrimaryKey(nameof(PO_ID), nameof(ProductID))] // Định nghĩa khóa chính tổ hợp
    public class PoDetail
    {
        public int PO_ID { get; set; }
        [ForeignKey("PO_ID")]
        public virtual PoHeader PoHeader { get; set; }

        public int ProductID { get; set; }
        [ForeignKey("ProductID")]
        public virtual Product Product { get; set; }

        public int QtyOrdered { get; set; }
    }
}
