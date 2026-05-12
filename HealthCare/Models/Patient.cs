using System;
namespace HealthCare.Models
{
    public class Patient
    {
        public int PatientId { get; set; }
        public int? AppointmentId { get; set; }
        public string? FullName { get; set; }
        public string? YearOld { get; set; }
        public int? Gender { get; set; }
        public string? NSSF { get; set; }
        public string? Related { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool? IsActive { get; set; }
    }
}

