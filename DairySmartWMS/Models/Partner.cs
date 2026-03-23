using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DairySmartWMS.Models
{
    [Table("MST_PARTNER")]
    public class Partner
    {
        [Key]
        public int PartnerID { get; set; }

        [Required, StringLength(200)]
        public string Name { get; set; }

        [StringLength(20)]
        public string Type { get; set; } // SUPPLIER hoặc CUSTOMER

        [StringLength(20)]
        public string Phone { get; set; }

        [StringLength(500)]
        public string Address { get; set; }
    }
}
