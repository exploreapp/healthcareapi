using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace HealthCare.Models.auth
{
    public class User : IdentityUser
    {
        public string? FullName { get; set; }
        public bool? Active { get; set; }
        public string? type { get; set; }
        public int? pin_code { get; set; }
        public string? plate_form { get; set; }
        public string? fcm_token { get; set; }
        public string? device_id { get; set; }
        public string? device_name { get; set; }
        public DateTime? created_at { get; set; }

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<CommentLike> CommentLikes { get; set; } = new List<CommentLike>();

    }
}

