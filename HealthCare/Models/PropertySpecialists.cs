using System;
using System.ComponentModel.DataAnnotations;

namespace HealthCare.Models
{
    public class PropertySpecialists
    {
        [Key]
        public int? Id { get; set; }
        public int? DepartmentId { get; set; }
        public long? PropertyId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public bool? Active { get; set; }
    }

    public class PropertySpecialistsDto
    {
        public int? Id { get; set; }
        public int? DepartmentId { get; set; }
        public string? DeptName { get; set; }
        public string? DeptNameKh { get; set; }
        public string? PropertyId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public bool? Active { get; set; }
    }

}

