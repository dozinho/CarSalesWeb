using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CarSales.Data;

namespace CarSales.Models
{
    public class Car
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(64)]
        public string Make { get; set; } = string.Empty;

        [Required]
        [MaxLength(64)]
        public string Model { get; set; } = string.Empty;

        [Required]
        public int Year { get; set; }

        [Required]
        [Column(TypeName = "decimal(12,2)")]
        public decimal Price { get; set; }

        [MaxLength(32)]
        public string? Color { get; set; }

        [MaxLength(128)]
        public string? ImageName { get; set; }

        public string? Description { get; set; }

        [MaxLength(64)]
        public string? Mileage { get; set; }

        [MaxLength(32)]
        public string? FuelType { get; set; }

        [MaxLength(32)]
        public string? Transmission { get; set; }

        [MaxLength(32)]
        public string? SellerPhone { get; set; }

        [MaxLength(128)]
        public string? SellerEmail { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? UpdatedDate { get; set; }

        [MaxLength(64)]
        public string? CreatedBy { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation property for the user who created it
        public string? ApplicationUserId { get; set; }
        public ApplicationUser? ApplicationUser { get; set; }

        // Helper properties
       // [NotMapped]
        //public string DisplayImage => string.IsNullOrWhiteSpace(ImageName) ? "camera_placeholder.png" : ImageName;
        [NotMapped]
        public string DisplayImage => string.IsNullOrWhiteSpace(ImageName) ? "camera_placeholder.png": $"cars/{ImageName}";


        [NotMapped]
        public string FullName => $"{Make} {Model} ({Year})";

        [NotMapped]
        public string FormattedPrice => $"${Price:N0}";
    }
}

