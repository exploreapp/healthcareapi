using System;
using System.ComponentModel.DataAnnotations;

namespace HealthCare.Models
{
    public class Devices
    {
        [Key]
        public int? Id { get; set; }
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? fcm_token { get; set; }
        public string? device_id { get; set; }
        public string? device_name { get; set; }
        public string? plate_form { get; set; }
        public string? ip_address { get; set; }
        public string? mac_address { get; set; }
        public DateTime? created_at { get; set; }
        public bool? is_active { get; set; }
    }


    public class DataChange
    {
        [Key]
        public int? Id { get; set; }
        public string? UserId { get; set; }
        public string? Old { get; set; }
        public string? New { get; set; }
        public string? Note { get; set; }
        public DateTime? Date { get; set; }
    }
}

