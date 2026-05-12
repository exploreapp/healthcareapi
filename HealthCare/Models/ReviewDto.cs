using System;
using HealthCare.Models.auth;

namespace HealthCare.Models
{
    public class ReviewDto
    {
        public long? Id { get; set; }
        public long? propertyId { get; set; }
        public double? Rating { get; set; }
        public string? Comment { get; set; }
     
        public string? UserPhoto { get; set; }

        public string? UserId { get; set; }

        public string? UserName { get; set; }

        //public User? User { get; set; }

        public string? ratingStars => GenerateStarRating(Rating);
        public string? date { get; set; }
        public DateTime? createdAt { get; set; }

        private string GenerateStarRating(double? rating)
        {
            if (!rating.HasValue) return "☆☆☆☆☆"; // No rating

            int fullStars = (int)Math.Floor(rating.Value);
            bool hasHalfStar = (rating.Value - fullStars) >= 0.5;
            int emptyStars = 5 - fullStars - (hasHalfStar ? 1 : 0);

            return new string('★', fullStars) +
                   (hasHalfStar ? "½" : "") +
                   new string('☆', emptyStars);
        }

    }

    public class PagedResult1<T>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public List<T> Data { get; set; } = new List<T>();
    }



}

