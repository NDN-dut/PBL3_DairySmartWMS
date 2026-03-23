using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DairySmartWMS.Models
{
    [Table("MST_LOCATION")]
    public class Location
    {
        [Key]
        public int LocID { get; set; }

        [Required, StringLength(50)]
        public string BinCode { get; set; }

        [StringLength(20)]
        public string ZoneType { get; set; }

        public int CoordX { get; set; }
        public int CoordY { get; set; }
        public bool IsOccupied { get; set; }
    }
}
