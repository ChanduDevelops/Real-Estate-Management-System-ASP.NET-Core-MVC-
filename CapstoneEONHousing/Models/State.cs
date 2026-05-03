using System.ComponentModel.DataAnnotations;

namespace CapstoneEONHousing.Models
{
    public class State
    {
        [Key]
        public int StateId { get; set; }

        [Required]
        [StringLength(30)]
        public string StateName { get; set; }
    }
}