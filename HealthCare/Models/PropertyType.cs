using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthCare.Models
{
    [Table("PropertyTypes")]
    public class PropertyType
    {
       
        [Key]
        public int Id { get; set; }

        public string? code { get; set; } // 1 to 5 stars

        public string? NameEn { get; set; } // English review

        public string? NameKh { get; set; } // Khmer review (e.g., "សេវាល្អណាស់!")

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime? Date { get; set; }

        
    }
}

