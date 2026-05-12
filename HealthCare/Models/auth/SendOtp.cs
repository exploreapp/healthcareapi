using System;
namespace HealthCare.Models.auth
{
    public class SendOtp
    {
        public string? body { get; set; }
        public string? recipient { get; set; }
        public string? label { get; set; }
    }
}

