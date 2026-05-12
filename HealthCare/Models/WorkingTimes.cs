using System;
using System.ComponentModel.DataAnnotations;

namespace HealthCare.Models
{
    public class WorkingTimes
    {
        [Key]
        public int? Id { get; set; }
        public int? PropertyId { get; set; }
        public string? working_day { get; set; }
        public string? working_time { get; set; }
        public TimeSpan? from_time { get; set; }
        public TimeSpan? to_time { get; set; }
        public bool? active { get; set; }
    }


    public class WorkingTimesDto
    {
        public string? Id { get; set; }
        public string? PropertyId { get; set; }
        public string? working_day { get; set; }
        public string? working_dayKh { get; set; }
        public string? working_time { get; set; }
        public string? from_time { get; set; }
        public string? to_time { get; set; }
        public bool? active { get; set; }
    }
}

