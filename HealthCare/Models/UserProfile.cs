using System;
namespace HealthCare.Models
{
    public class UserProfile
    {
        public Guid? Id { get; set; }
        public string? FullName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime? Dob { get; set; }
        public string? IdentityNumber { get; set; }
        public int? Sex { get; set; } // 0=Female, 1=Male
        public int? Kilo { get; set; }
        public bool? IsActive { get; set; }
        public string? Photo { get; set; }
    }


    public class UpdateUserProfileDto
    {
        public long? Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Sex { get; set; }
        public int? Kilo { get; set; }
        public string? nssf_number { get; set; }
    }


    public class UpdatePhoneDto
    {
        //public long? Id { get; set; }
        public string? phoneNumber { get; set; }
        public string? Note { get; set; }
    }

}

