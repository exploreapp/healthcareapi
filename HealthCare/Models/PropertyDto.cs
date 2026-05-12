using System;
using Microsoft.SqlServer.Types;
using System.ComponentModel.DataAnnotations.Schema;
using HealthCare.Models.response;

namespace HealthCare.Models
{
    public class PropertyDto
    {
        public long? PropertyId { get; set; }
        public string? OrgEduNameKh { get; set; }
        public string? OrgEduNameEn { get; set; }
        public string? PropertyType { get; set; }

        public int? ProvinceCode { get; set; }
        public string? ProvinceNameKhmer { get; set; }

        public int? DistrictCode { get; set; }
        public string? DistrictNameKhmer { get; set; }

        public int? CommuneCode { get; set; }
        public string? CommuneNameKhmer { get; set; }

        public int? VillageCode { get; set; }
        public string? VillageNameKhmer { get; set; }
        public double Lat { get; set; }
        public double Lng { get; set; }
        public double? rating { get; set; }
        public string? reviews { get; set; }
        public double DistanceInKm { get; set; }
        public DateTime? CreateDate { get; set; }
        public bool? IsActive { get; set; }
        public string? ImageUrl { get; set; }
        public string? Address { get; set; }

        //public List<PropertyReview>? PropertyReviews { get; set; }
        public double? totalReview { get; set; }

        public int? departmentId { get; set; }
        public Categories? Department { get; set; }

        public string ratingStars => GenerateStarRating(Convert.ToDouble(rating));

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


    public class PropertyView
    {
        public long? PropertyId { get; set; }
        public string? OrgEduNameKh { get; set; }
        public string? OrgEduNameEn { get; set; }
        public string? DepartmentNameEn { get; set; }
        public string? DepartmentNameKh { get; set; }
        public int? DepartmentId { get; set; }
        public string? Address { get; set; }
        public long? Rating { get; set; }
        public int? Reviews { get; set; }
        public string? photo { get; set; }
    }

    public class PagedResult<T>
    {
        public int TotalCount { get; set; }  // total number of rows
        public List<T>? Items { get; set; }   // current page items
    }

}

