using System;
namespace HealthCare.Models.auth
{
    public class VerifyOtp
    {
        public string? otp_number { get; set; }
        public string? mobile_phone { get; set; }
        public string? project_id { get; set; }
    }

    public class OtpVerifyResponse
    {
        public string id { get; set; } = string.Empty;
        public bool? Success { get; set; }
        public string Message { get; set; } = "Invalid OTP";
    }
}

