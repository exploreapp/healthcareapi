using System;
using System.ComponentModel.DataAnnotations;

namespace HealthCare.Models
{
    public class RegisterModel
    {
        public string? UserName { get; set; }
        //public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
  
        public string? type { get; set; }
        public string? Password { get; set; }
        public string? ConfirmPassword { get; set; }
        //public int? pin_code { get; set; }
        public string? plate_form { get; set; }
        public string? fcm_token { get; set; }
        public string? device_id { get; set; }
        public string? device_name { get; set; }
        //public DateTime? created_at { get; set; }
        public List<string> Roles { get; set; } = new();

        public DateTime? dob { get; set; }
        public string? identity_number { get; set; }
        public string? nssf_nmber { get; set; }
        public string? Sex { get; set; }
        public int? Age { get; set; }
        //public int? kilo { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        //public int? YearOld { get; set; }
    }

    public class DoctorRegisterModel
    {
        public string? UserName { get; set; }
        //public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public long? PropertyId { get; set; }
        public string? type { get; set; }
        public string? Password { get; set; }
        public string? ConfirmPassword { get; set; }
        //public int? pin_code { get; set; }
        public string? plate_form { get; set; }
        public string? fcm_token { get; set; }
        public string? device_id { get; set; }
        public string? device_name { get; set; }
        //public DateTime? created_at { get; set; }
        public List<string> Roles { get; set; } = new();

        public DateTime? dob { get; set; }
        public string? identity_number { get; set; }
        public string? nssf_nmber { get; set; }
        public string? Sex { get; set; }
        public int? Age { get; set; }
        //public int? kilo { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        //public int? YearOld { get; set; }
    }

    public class ResetModel
    {
        public string? PhoneNumber { get; set; }
        public string? identity_number { get; set; }
 
    }

    public class ResetUserName
    {
        public string? newUsername { get; set; }

    }

    public class ResetPasswordRequest
    {
        public string? PhoneNumber { get; set; }

        [Required, MinLength(6)]
        public string? NewPassword { get; set; }
     
    }
}

