using System;
using System.ComponentModel.DataAnnotations;

namespace HealthCare.Models
{
    public class PropertyImages
    {
        [Key]
        public long Id { get; set; }
        public long? PropertyId { get; set; }

        public string FileName { get; set; } = null!;
        public string UniqueFileName { get; set; } = null!;
        public string ContentType { get; set; } = null!;
        public long FileSize { get; set; }

        public string ImageUrl { get; set; } = null!;
        public string ImageType { get; set; } = null!; // Logo, Banner, etc.

        public string? UploadedBy { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;

        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
    }

    public class UploadPropertyImageDto
    {
        public IFormFile? File { get; set; }
        public long? PropertyId { get; set; }
        //public string? UserId { get; set; }
        //public string? FullName { get; set; }
        //public string? UserName { get; set; }
    }

    public class PropertyImagesDto
    {
        public string? Id { get; set; }
        public string? PropertyId { get; set; }

        public string? FileName { get; set; } = null!;
        public string? UniqueFileName { get; set; } = null!;
        public string? ContentType { get; set; } = null!;
        public string? FileSize { get; set; }

        public string? ImageUrl { get; set; } = null!;
        public string? ImageType { get; set; } = null!; // Logo, Banner, etc.

        public string? UploadedBy { get; set; }
        public DateTime? UploadedAt { get; set; }
        public bool IsActive { get; set; } = true;

        public bool IsDeleted { get; set; } = false;
        public string? DeletedAt { get; set; }
    }
}

