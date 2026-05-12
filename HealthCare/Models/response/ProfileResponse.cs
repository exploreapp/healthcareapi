using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthCare.Models.response
{

    public class DataResponse {

        public string? message { get; set; }
        public bool? success { get; set; }
        public ProfileResponse? data { get; set; }
        //public List<Departments>? categories { get; set; }
    }

    public class ScheduleResponse
    {
        public string? message { get; set; }
        public bool? success { get; set; }
        public DoctorsProfileDetails? data { get; set; }
        public List<DoctorSchedules>? schedules { get; set; }
    }

    public class ProfileResponse
    {
        public string? Id { get; set; }
        public long? profileId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string dob { get; set; } = string.Empty;
        public string identity_number { get; set; } = string.Empty;
        public string sex { get; set; } = string.Empty;
        public string? kilo { get; set; }
        public string? nssf_nmber { get; set; }
        public bool? is_active { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string photo { get; set; } = string.Empty;
        public string userName { get; set; } = string.Empty;
        public string phoneNumber { get; set; } = string.Empty;
        public string? property_name_en { get; set; } = string.Empty;
        public string? property_name_kh { get; set; } = string.Empty;
    }

    [Table("Departments")]
    public class Categories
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

