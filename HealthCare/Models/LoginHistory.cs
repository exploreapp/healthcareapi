using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthCare.Models
{
    [Table("LoginHistory")]
    public class LoginHistory
    {
        [Key]
        public int? Id { get; set; }
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public string? fcm_token { get; set; }
        public string? device_id { get; set; }
        public string? device_name { get; set; }
        public string? plate_form { get; set; }
        public DateTime? login_date { get; set; }
    }
}

