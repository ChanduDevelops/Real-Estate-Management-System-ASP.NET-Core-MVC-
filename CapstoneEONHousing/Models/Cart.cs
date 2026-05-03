using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace CapstoneEONHousing.Models
{
    public class Cart
    {
        [Key]
        public int CartId { get; set; }

        [Required]
        public int BuyerId { get; set; }

        [Required]
        public int PropertyId { get; set; }

        [ForeignKey("BuyerId")]
        public virtual Buyer? Buyer { get; set; }

        [ForeignKey("PropertyId")]
        public virtual Property? Property { get; set; }
    }
}