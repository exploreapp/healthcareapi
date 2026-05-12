using System;
namespace HealthCare.Models.response
{
    public class KycResult
    {
        public string FullName { get; set; } = string.Empty;
        public string DateOfBirth { get; set; } = string.Empty;
        public string IdNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string RawText { get; set; } = string.Empty;
        public bool FaceMatch { get; set; }
        public double FaceMatchConfidence { get; set; }
    }
}

