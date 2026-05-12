using System;
namespace HealthCare.Models
{
    public class CommentDto
    {
        public int CommentId { get; set; }
        public string? UserId { get; set; }
        public string UserName { get; set; } = null!;
        public string Content { get; set; } = null!;
        public int? Rating { get; set; }
        public int LikesCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<CommentDto> Replies { get; set; } = new();
    }
}

