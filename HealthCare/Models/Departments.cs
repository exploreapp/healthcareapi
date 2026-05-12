using System;
using System.ComponentModel.DataAnnotations;

namespace HealthCare.Models
{
    public class PropertyFavorites
    {
        [Key]
        public int? Id { get; set; }
        public string? UserId { get; set; }
        public int? PropertyId { get; set; }
        public bool? Favorite { get; set; }
    }


    public class Departments
    {
        [Key]
        public int? Id { get; set; }
        public string? name_kh { get; set; }
        public string? name_en { get; set; }
        public string? icon { get; set; }
        public DateTime? create_date { get; set; }
        public bool? is_active { get; set; }
    }
}

