using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthCare.Models
{
    public class Notifications
    {
        [Key]
        public int Id { get; set; }
        public string UserId { get; set; } = "";
        public string Title { get; set; } = "";
        public string Body { get; set; } = "";
        public string Type { get; set; } = "";
        public int? RefId { get; set; }
        public bool? IsRead { get; set; }
        public DateTime? CreatedAt { get; set; }

        public TimeSpan? NotificationTime { get; set; }

        [NotMapped]
        public string NotificationTimeFormatted
        {
            get
            {
                if (!NotificationTime.HasValue) return string.Empty;
                return DateTime.Today
                    .Add(NotificationTime.Value)
                    .ToString("hh:mm tt");   // AM/PM format
            }
        }
    }

    public class CreateNotificationDto
    {
        public string UserId { get; set; } = "";
        //public string FcmToken { get; set; } = "";
        public string Title { get; set; } = "";
        public string Body { get; set; } = "";
        public string Type { get; set; } = "";
        public string? RefId { get; set; }
    }


    public class NotificationsView
    {
        public int Id { get; set; }
        //public string? AppointmentTime { get; set; }
        public string? UserId { get; set; }

        public string? Title { get; set; }
        //public string? BookedByUserId { get; set; }
        public string? Body { get; set; }
        public string? Type { get; set; }
        public int? RefId { get; set; }
        public bool? IsRead { get; set; }
        public DateTime? CreatedAt { get; set; }
    }

    public class NotificationQuery
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        //public DateTime? FromDate { get; set; }
        //public DateTime? ToDate { get; set; }
        public string? Type { get; set; }
        public bool? IsRead { get; set; }
    }

    public class SaveDeviceTokenDto
    {
        public string? UserId { get; set; }
        public string? DeviceId { get; set; }
        public string? FcmToken { get; set; }
    }


}

