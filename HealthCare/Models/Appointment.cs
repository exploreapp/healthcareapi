using System;
namespace HealthCare.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }
        public int? PropertyId { get; set; }
        public int? SpecialistId { get; set; }
        public int? ScheduleId { get; set; }
        public DateTime? AppointmentDate { get; set; }
        public TimeSpan? AppointmentTime { get; set; }
        public TimeSpan? AppointmentEndTime { get; set; }
        public string? BookedByUserId { get; set; }
        public string? Status { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        public bool? Active { get; set; }
        public string? StatusBy { get; set; }
    }


    public class CreateAppointmentDto
    {
        public int PropertyId { get; set; }
        public DateTime? AppointmentDate { get; set; }
        public string? AppointmentTime { get; set; }
 
        public bool? BookForAnother { get; set; } = false;
        public string? Note { get; set; }

        public string? FullName { get; set; }
        public string? Related { get; set; }
        public string? NSSF { get; set; }
        public string? YearOld { get; set; }
        public int? Gender { get; set; }

    }

    public class UpdateStatus
    {
        public int id { get; set; }
        public string? status { get; set; }

    }

}

