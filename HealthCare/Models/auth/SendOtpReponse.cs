using System;
namespace HealthCare.Models.auth
{
    public class SendOtpReponse
    {
        public string id { get; set; } = string.Empty;
        public bool? Success { get; set; }
        public string? Message { get; set; } 
        

    }
}

