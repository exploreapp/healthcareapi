using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthCare.Models
{
    [Table("PhoneVerify")]
    public class PhoneVerified
    {

        [Key]
        public int Id { get; set; }
        public string PhoneNumber { get; set; } = null!;
        public string? OTP { get; set; } = null!;
        public bool? Verified { get; set; }
        public DateTime? Date { get; set; }

          
    }
}

