using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DairySmartWMS.Models
{
    [Table("MST_PRODUCT")]
    public class Product
    {
        [Key]
        public int ProductID { get; set; }

        [Required, StringLength(50)]
        public string SKU { get; set; }

        [Required, StringLength(200)]
        public string ProductName { get; set; }

        [StringLength(50)]
        public string Unit { get; set; }

        [StringLength(20)]
        public string StorageReq { get; set; } // AMBIENT/CHILLED/FROZEN

        public int MinStock { get; set; }
    }
}
