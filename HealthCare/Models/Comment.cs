using System;
using System.ComponentModel.DataAnnotations;
using HealthCare.Models.auth;

namespace HealthCare.Models
{
    public class Comment
    {
        [Key]
        public int CommentId { get; set; }
        public string? UserId { get; set; }
        public int? ParentCommentId { get; set; }
        public string Content { get; set; } = null!;
        public int? Rating { get; set; }  // 1-5 stars for top-level comments
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public int PostId { get; set; }
        public User User { get; set; } = null!;
        public Comment? ParentComment { get; set; }
        public ICollection<Comment> Replies { get; set; } = new List<Comment>();
        public ICollection<CommentLike> Likes { get; set; } = new List<CommentLike>();
        public bool? Active { get; set; }
    }

    public class CommentLike
    {
        [Key]
        public int LikeId { get; set; }
        public int CommentId { get; set; }
        public string? UserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Comment Comment { get; set; } = null!;
        public User User { get; set; } = null!;
    }
}

