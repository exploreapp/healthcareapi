using System;
using System.ComponentModel.DataAnnotations;

namespace HealthCare.Models
{
    public class Adverties
    {
        [Key]
        public int Id { get; set; }
        public string? ImageUrl { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }

        // expired date (SQL type: date / datetime)
        public DateTime Expired { get; set; }

        // duration (SQL type: int)
        public int Duration { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool Active { get; set; }
    }
}

