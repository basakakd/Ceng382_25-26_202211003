using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Northwind.Mvc.Models
{
    public class ShippersContactInfo
    {
        [Key]
        public int ContactInfoId { get; set; }

        [Required]
        public int ShipperId { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(200)]
        public string? Website { get; set; }

        [StringLength(30)]
        public string? Phone { get; set; }

        [StringLength(200)]
        public string? Address { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(100)]
        public string? Country { get; set; }

        [StringLength(20)]
        public string? PostalCode { get; set; }

        [ForeignKey("ShipperId")]
        public virtual Shipper? Shipper { get; set; }
    }
}