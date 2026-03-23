using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DairySmartWMS.Models
{
    [Table("OUT_TASK")]
    public class WarehouseTask // Đổi tên class tránh trùng keyword Task của C#
    {
        [Key]
        public int TaskID { get; set; }

        [StringLength(50)]
        public string Type { get; set; } // PUTAWAY/PICKING

        public int RefID { get; set; }

        public int ProductID { get; set; }
        [ForeignKey("ProductID")]
        public virtual Product Product { get; set; }

        public int FromLoc { get; set; }
        public int ToLoc { get; set; }

        public int Qty { get; set; }

        public int EmpID { get; set; }
        [ForeignKey("EmpID")]
        public virtual Employee Employee { get; set; }

        [StringLength(20)]
        public string Status { get; set; }
    }
}
