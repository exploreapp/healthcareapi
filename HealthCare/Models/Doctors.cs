using System;
using System.ComponentModel.DataAnnotations;

namespace HealthCare.Models
{
    public class Doctors
    {
        [Key]
        public int? Id { get; set; }
        public string? profileId { get; set; }
        public string? userId { get; set; }
        public int? departmentId { get; set; }
        public long? propertyId { get; set; }
        public string? RoleId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public bool? Active { get; set; }
  
    }

    public class DoctorsDto
    {
        public int? Id { get; set; }
        public string? profileId { get; set; }
        public string? fullName { get; set; }
        public int? departmentId { get; set; }
        public string? departmentName { get; set; }
        public long? propertyId { get; set; }
        public string? RoleId { get; set; }
        public string? RoleName { get; set; }
        public string? profilePic { get; set; }
        public string? phoneNumber { get; set; }

    }

    public class DoctorsProfile
    {
        public string? Id { get; set; }
        public long? profileId { get; set; }
        public string? fullName { get; set; }
        public string? roleNameEn { get; set; }
        public string? roleNameKh { get; set; }
        public long? PropertyId { get; set; }
        public bool? is_active { get; set; }
        public string? deptNameEn { get; set; }
        public string? deptNameKh { get; set; }
        public string? photo { get; set; }
        public string? phoneNumber { get; set; }

    }

    public class DoctorsProfileDetails
    {
        public string? Id { get; set; }
        public long? profileId { get; set; }
        public string? fullName { get; set; }
        public string? roleNameEn { get; set; }
        public string? roleNameKh { get; set; }
        public long? rating { get; set; }
        public int? reviews { get; set; }
        public long? PropertyId { get; set; }
        public bool? is_active { get; set; }
        public string? deptNameEn { get; set; }
        public string? deptNameKh { get; set; }
        public string? photo { get; set; }
        public string? phoneNumber { get; set; }
        public string? property_photo { get; set; }
        //public ICollection<DoctorSchedules> DoctorSchedulesDtos { get; set; } = null!;

    }


    public class DoctorSchedules
    {
        [Key]
        public int? Id { get; set; }
        public long? ProfileId { get; set; }
        public long? PropertyId { get; set; }
        public int? DoctorId { get; set; }
        public string? userId { get; set; }
        public DateTime? AppointmentDate { get; set; }
        public TimeSpan? AppointmentTime { get; set; }
        public bool? IsFree { get; set; }

    }

    public class DoctorSchedulesDto
    {
        public int? Id { get; set; }
        public long? PropertyId { get; set; }
        public int? DoctorId { get; set; }
        public string? userId { get; set; }
        public DateOnly? AppointmentDate { get; set; }
        public TimeSpan? AppointmentTime { get; set; }
        public bool? IsFree { get; set; }

    }
}

