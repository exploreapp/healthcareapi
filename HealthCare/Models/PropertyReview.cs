using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthCare.Models
{
    [Table("PropertyReviews")]
    public class PropertyReview
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public long PropertyId { get; set; }

        //[Required]
        [Range(1, 5)]
        public double? Rating { get; set; } // 1 to 5 stars

        [MaxLength(1000)]
        public string? ReviewTextEn { get; set; } // English review

        [MaxLength(1000)]
        public string? ReviewTextKh { get; set; } // Khmer review (e.g., "សេវាល្អណាស់!")

        [MaxLength(128)]
        public string? UserId { get; set; } // Optional: link to AspNetUsers

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;

        public bool IsDeleted { get; set; } = false;

        public int? DoctorId { get; set; }

        public DateTime? DeletedAt { get; set; } 

        public DateTime? UpdatedAt { get; set; } 

        // Navigation
        [ForeignKey("PropertyId")]
        public Property Property { get; set; } = null!;
    }

    public class AddReviewDto
    {
        public int PropertyId { get; set; }
        public int? Rating { get; set; }
        public string? ReviewTextEn { get; set; }
        public string? ReviewTextKh { get; set; }
        public int? DoctorId { get; set; }
    }

    public class PropertyReviewDto
    {
        public long? Id { get; set; }
        public ICollection<ReviewDto> Reviews { get; set; } = new List<ReviewDto>();
    }

    public class EditPropertyReviewDto
    {

        public long? PropertyId { get; set; }

        //[Required]
        [Range(1, 5)]
        public double? Rating { get; set; } // 1 to 5 stars

        [MaxLength(1000)]
        public string? ReviewTextEn { get; set; } // English review

        public int? DoctorId { get; set; }

        public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;

 
    }

}

