using System;
namespace HealthCare.Models
{
    public class Relative
    {
        public int RelativeId { get; set; }
        public string? UserId { get; set; }
        public string? RelativeName { get; set; }
        public string? RelationType { get; set; }
        public int? PatientId { get; set; }
        public bool? Active { get; set; }
    }
}

