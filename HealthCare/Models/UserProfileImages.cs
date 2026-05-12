using System;
using System.ComponentModel.DataAnnotations;

namespace HealthCare.Models
{
    public class UserProfileImages
    {
        [Key]
        public long? Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string ProfileImageUrl { get; set; } = string.Empty;
        public string Photos { get; set; } = string.Empty;
        public string Ext { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool? Active { get; set; }
    }

    public class UploadProfileImageDto
    {
        public IFormFile? File { get; set; }
        //public string? UserId { get; set; }
        //public string? FullName { get; set; }
        //public string? UserName { get; set; }
    }
}

