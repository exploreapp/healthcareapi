using System;
namespace HealthCare.Models
{
    public class AdvertiesDto
    {
        public int Id { get; set; }
        public string? ImageUrl { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public string? Expired { get; set; } // formatted date
        public int? Duration { get; set; }
        public string? CreatedAt { get; set; }
        public bool? Active { get; set; }
    }
}

