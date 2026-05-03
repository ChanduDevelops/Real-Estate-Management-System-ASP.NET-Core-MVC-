using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CapstoneEONHousing.Models
{
    public class Property
    {
        [Key]
        public int PropertyId { get; set; }

        [Required]
        [StringLength(50)]
        public string PropertyName { get; set; }

        [Required]
        [StringLength(15)]
        public string PropertyType { get; set; }  // "Apartment", "Villa", etc.

        [Required]
        [StringLength(10)]
        public string PropertyOption { get; set; }  // "Sell" or "Rent"

        [StringLength(250)]
        public string Description { get; set; }

        [Required]
        [StringLength(250)]
        public string Address { get; set; }
        // [Required]
        // [StringLength(50)]
        // public string State? { get; set; }

        [Required]
        public decimal PriceRange { get; set; }

        public decimal? InitialDeposit { get; set; }  // Nullable for sales

        [Required]
        [StringLength(25)]
        public string Landmark { get; set; }

        [Required]
        public bool IsActive { get; set; }  // Active or Deactivated

        [Required]
        public int SellerId { get; set; }

        // Foreign Key
        [ForeignKey("SellerId")]
        public virtual Seller? Seller { get; set; }
        public string? DeactivationReason { get; set; }
    }
}