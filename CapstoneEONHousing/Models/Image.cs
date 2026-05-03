using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CapstoneEONHousing.Models
{
    public class Image
    {
        [Key]
        public int ImageId { get; set; }

        [Required]
        public int PropertyId { get; set; }

        [Required]
        [StringLength(255)]
        public string ImagePath { get; set; }  // ✅ Store file path instead of byte array

        [ForeignKey("PropertyId")]
        public virtual Property Property { get; set; }
    }
}
