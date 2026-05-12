using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.OpenApi.Services;

namespace HealthCare.Models.response
{
    [NotMapped]
    public class SearchResultResponse
    {
        public bool? IsLoading { get; set; }
        public List<SearchResults>? Results { get; set; }   // MUST BE PUBLIC
        //public List<SearchHistory>? History { get; set; }
        public string? Error { get; set; }
    }


    public class SearchResults
    {

        public long? Id { get; set; }
        public string? NameKh { get; set; }
        public string? NameEn { get; set; }
        public string? Address { get; set; }
        public string? RoleOrDepartment { get; set; }
        public string? DeptName { get; set; }
        public string? photo { get; set; }
        public string? Type { get; set; }
        public string? Rating { get; set; }

        //public string ratingStars => GenerateStarRating(Convert.ToDouble(Rating));

        //private string GenerateStarRating(double? rating)
        //{
        //    if (!rating.HasValue) return "☆☆☆☆☆"; // No rating

        //    int fullStars = (int)Math.Floor(rating.Value);
        //    bool hasHalfStar = (rating.Value - fullStars) >= 0.5;
        //    int emptyStars = 5 - fullStars - (hasHalfStar ? 1 : 0);

        //    return new string('★', fullStars) +
        //           (hasHalfStar ? "½" : "") +
        //           new string('☆', emptyStars);
        //}

    }


    public class SearchHistory
    {
        [Key]
        public int Id { get; set; }
        public string? UserId { get; set; }
        public string? Keyword { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public bool? IsDeleted { get; set; }
        public bool? IsActive { get; set; }
    }

    public class SearchHistoryDto
    {
        public string? UserId { get; set; }
        public string? Keyword { get; set; }
    }

    public class Item
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }

  

}

