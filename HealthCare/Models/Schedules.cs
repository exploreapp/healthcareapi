using System;
using System.ComponentModel.DataAnnotations;

namespace HealthCare.Models
{
    public class Schedules
    {
        [Key]
        public int ScheduleId { get; set; }
        public string? ProfileId { get; set; }
        public byte DayOfWeek { get; set; } // 1=Sunday, 7=Saturday
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int SlotDurationMinutes { get; set; }
        public bool IsActive { get; set; }
        public int PropertyId { get; set; }
        public string Note { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int DepartmentId { get; set; }
        public string Status { get; set; } = string.Empty; // e.g., "Pending", "Done"
        public DateTime Date { get; set; } // Scheduled date
        public string Description { get; set; } = string.Empty;
        
    }
}

