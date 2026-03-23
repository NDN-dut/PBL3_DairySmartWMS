using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DairySmartWMS.Models
{
    [Table("SYS_LOG")]
    public class SysLog
    {
        [Key]
        public long LogID { get; set; }

        [StringLength(100)]
        public string TableName { get; set; }

        [StringLength(100)]
        public string RecordID { get; set; }

        [StringLength(50)]
        public string Action { get; set; }

        public int EmpID { get; set; }
        [ForeignKey("EmpID")]
        public virtual Employee Employee { get; set; }

        public DateTime Timestamp { get; set; }
    }
}
