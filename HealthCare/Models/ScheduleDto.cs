using System;
namespace HealthCare.Models
{
    public class ScheduleDto
    {
        public int ScheduleId { get; set; }
        public string? ProfileId { get; set; }
        public string? UserId { get; set; }
        public string? Date { get; set; } // Scheduled date
        public string PropertyName { get; set; } = string.Empty;// 1=Sunday, 7=Saturday
        public string StartTime { get; set; } = string.Empty;  // formatted as HH:mm
        public string EndTime { get; set; } = string.Empty;   // formatted as HH:mm
        public string? SpecialistName { get; set; }
        public bool IsActive { get; set; }
        public long? PropertyId { get; set; }
        public int SpecialistId { get; set; }
        public string Note { get; set; } = string.Empty;
        public string? CreatedAt { get; set; }
        public int DepartmentId { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? SpecialistPosition { get; set; }
        public string Description { get; set; } = string.Empty;
        public string photo { get; set; } = string.Empty;
        public string PropertyAddress { get; set; } = string.Empty;
    }


    public class AppointmentDto
    {
        public int AppointmentId { get; set; }
        //public string? AppointmentTime { get; set; }
        public string? AppointmentTime { get; set; }
        
        public string? Status { get; set; }
        public string? BookedByUserId { get; set; }
        public string? AccountName { get; set; }
        public string? AppointmentDate { get; set; } 
        public string? PatientName { get; set; } 
        public string? Gender { get; set; }
        public string? NSSF { get; set; } 
        public string? PropertyNameKh { get; set; }
        public string? PropertyNameEn { get; set; }
        public long? PropertyId { get; set; }
        public string? PropertyAddress { get; set; }
        public string? photo { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? DoctorName { get; set; }
        public string? SpecialistsEn { get; set; }
        public string? SpecialistsKh { get; set; }
    }


    public class AppointmentDtoUp
    {
        public int AppointmentId { get; set; }
        //public string? AppointmentTime { get; set; }
        public string? AppointmentTime { get; set; }
        public string? DoctorPhone { get; set; }
        public string? Status { get; set; }
        public string? BookedByUserId { get; set; }
        public string? AccountName { get; set; }
        public string? AppointmentDate { get; set; }
        public string? PatientName { get; set; }
        public string? Gender { get; set; }
        public string? NSSF { get; set; }
        public string? PropertyNameKh { get; set; }
        public string? PropertyNameEn { get; set; }
        public long? PropertyId { get; set; }
        public string? PropertyAddress { get; set; }
        public string? photo { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? DoctorName { get; set; }
        public string? SpecialistsEn { get; set; }
        public string? SpecialistsKh { get; set; }
    }


    public class AppointmentDtoView
    {
        public int AppointmentId { get; set; }
        //public string? AppointmentTime { get; set; }
        public string? AppointmentTime { get; set; }
       
        public string? Status { get; set; }
        //public string? BookedByUserId { get; set; }
        public string? AccountName { get; set; }
        public string? AppointmentDate { get; set; }
        public string? PatientName { get; set; }
        public string? Gender { get; set; }
        public string? NSSF { get; set; }
        public string? PropertyNameKh { get; set; }
        public string? PropertyNameEn { get; set; }
        public long? PropertyId { get; set; }
        public string? photo { get; set; }
        public string? PropertyAddress { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? DoctorName { get; set; }
        public string? SpecialistsEn { get; set; }
        public string? SpecialistsKh { get; set; }
    }

    public class AppointmentDtoViewUp
    {
        public int AppointmentId { get; set; }
        //public string? AppointmentTime { get; set; }
        public string? AppointmentTime { get; set; }
        public string? DoctorPhone { get; set; }
        public string? Status { get; set; }
        //public string? BookedByUserId { get; set; }
        public string? AccountName { get; set; }
        public string? AppointmentDate { get; set; }
        public string? PatientName { get; set; }
        public string? Gender { get; set; }
        public string? NSSF { get; set; }
        public string? PropertyNameKh { get; set; }
        public string? PropertyNameEn { get; set; }
        public long? PropertyId { get; set; }
        public string? photo { get; set; }
        public string? PropertyAddress { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? DoctorName { get; set; }
        public string? SpecialistsEn { get; set; }
        public string? SpecialistsKh { get; set; }
    }


    public class ScheduleDtoView
    {
        public int? ScheduleId { get; set; }
        //public string? AppointmentTime { get; set; }
        public string? AppointmentTime { get; set; }
        public TimeSpan AppointTime { get; set; }
        //public string? Status { get; set; }
        public string? BookedByUserId { get; set; }
        //public string? AccountName { get; set; }
        public string? AppointmentDate { get; set; }
        //public string? PatientName { get; set; }
        //public string? Gender { get; set; }
        //public string? NSSF { get; set; }
        public string? PropertyNameEn { get; set; }
        public string? PropertyNameKh { get; set; }
        //public long? PropertyId { get; set; }
        public string? photo { get; set; }
        public string? PropertyAddress { get; set; }
        public DateTime? AppointDate { get; set; }
        public string? DoctorName { get; set; }
        public string? SpecialistsEn { get; set; }
        public string? SpecialistsKh { get; set; }
    }


    public class ScheduleDoctor
    {
        public int? ScheduleId { get; set; }
        public string? Status { get; set; }
        public string? StatusBy { get; set; }
        public string? AppointmentTime { get; set; }
        //public string? AccountName { get; set; }
        public string? AppointmentDate { get; set; }
        public string? AppointmentToday { get; set; }
        public TimeSpan AppointTime { get; set; }
        public DateTime? AppointDate { get; set; }
        public string? PropertyNameEn { get; set; }
        public string? PropertyNameKh { get; set; }
        //public long? PropertyId { get; set; }
        public string? photo { get; set; }
        public string? PropertyAddress { get; set; }
        public string? DoctorName { get; set; }
        public string? SpecialistsEn { get; set; }
        public string? SpecialistsKh { get; set; }
    }



}

