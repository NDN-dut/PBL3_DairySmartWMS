using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DairySmartWMS.Models
{
    [Table("MST_EMPLOYEE")]
    public class Employee
    {
        [Key]
        public int EmpID { get; set; }

        [Required, StringLength(100)]
        public string FullName { get; set; }

        [StringLength(20)]
        public string Role { get; set; } // QC/PICKER/ADMIN
    }
}
