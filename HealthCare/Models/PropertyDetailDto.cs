using System;
namespace HealthCare.Models
{
    public class PropertyDetailDto
    {
        public long? Id { get; set; }
        public string? NameEn { get; set; }
        public string? NameKh { get; set; }
        public string? patients { get; set; }
        public string? experience { get; set; }
        public double? AverageRating { get; set; }
        public string? TotalReviews { get; set; }
        public string? AddressEn { get; set; }
        public string? AddressKh { get; set; }
        public string? about { get; set; }
        public string? working_time { get; set; }
        public string? Description { get; set; }
        public string? working_day { get; set; }
        //public List<ReviewDto>? Reviews { get; set; }
        //public ICollection<ReviewDto> Reviews { get; set; } = new List<ReviewDto>();
        public ICollection<PropertyImages> PropertyImages { get; set; } = new List<PropertyImages>();
        public ICollection<PropertySpecialistsDto> PropertySpecialists { get; set; } = new List<PropertySpecialistsDto>();
        public ICollection<WorkingTimes> WorkingTimes { get; set; } = new List<WorkingTimes>();
      

    }


    public class DoctorDetailDto
    {
        public long? Id { get; set; }
        public string? Name { get; set; }
        public string? patients { get; set; }
        public string? experience { get; set; }
        public double? AverageRating { get; set; }
        public string? TotalReviews { get; set; }
        public string? Address { get; set; }
        public string? about { get; set; }
        public string? working_time { get; set; }
        public string? Description { get; set; }
        public string? working_day { get; set; }
        //public List<ReviewDto>? Reviews { get; set; }
        //public ICollection<ReviewDto> Reviews { get; set; } = new List<ReviewDto>();
        public ICollection<PropertyImages> PropertyImages { get; set; } = new List<PropertyImages>();
        public ICollection<PropertySpecialistsDto> PropertySpecialists { get; set; } = new List<PropertySpecialistsDto>();
        public ICollection<WorkingTimes> WorkingTimes { get; set; } = new List<WorkingTimes>();

        public DoctorsDto? doctorsDto { get; set; }

    }
}

