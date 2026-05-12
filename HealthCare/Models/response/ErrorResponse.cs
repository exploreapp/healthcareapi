using System;
namespace HealthCare.Controllers.Models
{
    public class ErrorResponse
    {
        public string Code { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public int? Error_Code { get; set; }
    }
}

