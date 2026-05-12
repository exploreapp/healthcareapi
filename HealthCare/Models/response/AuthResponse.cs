using System;
namespace HealthCare.Controllers.Models
{
    public class AuthResponse
    {
        public bool? success { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime Expiration { get; set; }
    }
}

