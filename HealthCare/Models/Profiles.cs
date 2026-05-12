using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthCare.Models
{
    public class Profiles
    {
        [Key]
        public long? Id { get; set; }
        public string? UserId { get; set; }
        public string? FullName { get; set; }
        public string? FullNameKh { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? email { get; set; }
        public string? phone_number { get; set; }
        public string? identity_number { get; set; }
        public string? nssf_nmber { get; set; }
        public string? Address { get; set; }
        public string? Sex { get; set; }
        public int? Age { get; set; }
        public int? kilo { get; set; }
        public string? type { get; set; }
        public int? YearOld { get; set; }
        public bool? is_deleted { get; set; }
        public bool? is_active { get; set; }
        public DateTime? dob { get; set; }
        public DateTime? created_at { get; set; }
        public DateTime? updated_at { get; set; }
    }

   

  


}

