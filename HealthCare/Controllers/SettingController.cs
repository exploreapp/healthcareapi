using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using FirebaseAdmin.Messaging;
using HealthCare.Controllers.Models;
using HealthCare.Models;
using HealthCare.Models.auth;
using HealthCare.Models.Context;
using HealthCare.Models.response;
using HealthCare.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.SqlServer.Types;
using NetTopologySuite;
using NetTopologySuite.Geometries;
using Newtonsoft.Json.Linq;
using SkiaSharp;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HealthCare.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SettingController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _config;
        private readonly ApplicationDbContext _context;
        private readonly IPropertyService _propertyService;
        private readonly IWebHostEnvironment _env;
        private readonly GeometryFactory _geometryFactory;

        public SettingController(UserManager<User> userManager, IConfiguration config, RoleManager<IdentityRole> roleManager, ApplicationDbContext context, IPropertyService propertyService, IWebHostEnvironment env)
        {
            _userManager = userManager;
            _config = config;
            _roleManager = roleManager;
            _context = context;
            _propertyService = propertyService;
            _env = env;
            _geometryFactory = NtsGeometryServices.Instance.CreateGeometryFactory(srid: 4326);
        }

        private double ToRadians(double deg) => deg * (Math.PI / 180);

        //[Authorize]
        [HttpGet("hospitals/top3")]
        public async Task<IActionResult> GetTopNearby(double lat, double lng, int top = 10, int page = 1, int pageSize = 20)
        {
            var properties = await _context.Properties
            .Where(x => x.PropertyType == "H" && x.IsActive == true)
            .AsNoTracking()
            .ToListAsync(); // fetch all rows

       
            const string DefaultImage = "/uploads/images/defaults/no-image.png";


            // Get latest image per PropertyId
            var latestImages = await _context.PropertyImages
                .Where(img => !img.IsDeleted && img.IsActive && img.PropertyId.HasValue)
                .GroupBy(img => img.PropertyId)
                .Select(g => new
                {
                    PropertyId = g.Key!.Value,  // now definitely non-null
                    LatestImageUrl = g.OrderByDescending(img => img.UploadedAt)
                                      .Select(img => img.ImageUrl)
                                      .FirstOrDefault()
                })
                .ToDictionaryAsync(x => x.PropertyId, x => x.LatestImageUrl);


            var reviews = await _context.PropertyReviews
                .Where(img => !img.IsDeleted && img.IsActive)
                .GroupBy(img => img.PropertyId)
                .Select(g => new
                {
                    PropertyId = g.Key,
                    LatestImageUrl = g.OrderByDescending(img => img.CreatedAt)
                                      .Select(img => img.ReviewTextEn)
                                      .FirstOrDefault()
            }).ToDictionaryAsync(x => x.PropertyId, x => x.LatestImageUrl);

            var ratings = await _context.PropertyReviews
               .Where(img => !img.IsDeleted && img.IsActive)
               .GroupBy(img => img.PropertyId)
               .Select(g => new
               {
                   PropertyId = g.Key,
                   LatestImageUrl = g.OrderByDescending(img => img.CreatedAt)
                                     .Select(img => img.Rating)
                                     .FirstOrDefault()
               }).ToDictionaryAsync(x => x.PropertyId, x => x.LatestImageUrl);


            var total_reviews = await _context.PropertyReviews
               .Where(img => !img.IsDeleted && img.IsActive)
               .GroupBy(img => img.PropertyId)
               .Select(g => new
               {
                   PropertyId = g.Key,
                   LatestImageUrl = g.OrderByDescending(img => img.CreatedAt)
                                    .Select(img => img.ReviewTextEn).Count(),
               }).ToDictionaryAsync(x => x.PropertyId, x => x.LatestImageUrl);




            var result = properties.Select(p =>
                    {
                        double ToRadians(double deg) => deg * (Math.PI / 180);

                        double distanceInKm = 6371 * 2 * Math.Asin(
                            Math.Sqrt(
                                Math.Pow(Math.Sin((ToRadians(p.Lat - lat)) / 2), 2) +
                                Math.Cos(ToRadians(lat)) * Math.Cos(ToRadians(p.Lat)) *
                                Math.Pow(Math.Sin((ToRadians(p.Lng - lng)) / 2), 2)
                            )
                        );



                        return new PropertyDto
                        {
                            PropertyId = p.PropertyId,
                            OrgEduNameEn = p.OrgEduNameEn,
                            OrgEduNameKh = p.OrgEduNameKh,
                            ProvinceNameKhmer = p.ProvinceNameKhmer,
                            DistrictNameKhmer = p.DistrictNameKhmer,
                            CommuneNameKhmer = p.CommuneNameKhmer,
                            VillageNameKhmer = p.VillageNameKhmer,
                            Lat = p.Lat,
                            Lng = p.Lng,
                            IsActive = p.IsActive,
                            Address = (p.ProvinceNameKhmer ?? "") + "," +
                              (p.DistrictNameKhmer ?? "") + "," +
                              (p.CommuneNameKhmer ?? "") + "," +
                              (p.VillageNameKhmer ?? ""),

                            CreateDate = p.CreateDate,
                            PropertyType = p.PropertyType,
                            DistanceInKm = Math.Round(distanceInKm, 2),
                            ImageUrl = latestImages.TryGetValue(p.PropertyId ?? 0, out var url) ? url : DefaultImage,
                            reviews = reviews.TryGetValue(p.PropertyId ?? 0, out var review) ? review : "",
                            rating = ratings.TryGetValue(p.PropertyId ?? 0, out var rate) ? Convert.ToDouble(rate) : 0,
                            //reviews = reviews.Select(x => x.Value).FirstOrDefault(),
                            //rating = ratings.Select(x => x.Value).FirstOrDefault(),
                            totalReview = total_reviews.TryGetValue(p.PropertyId ?? 0, out var total_review) ? total_review : 0,
                        };
                    })
                    .OrderBy(h => h.DistanceInKm)
                    .Take(top)
                    .ToList();

            var totalCount = result.Count();
            var data = result
            .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            //return result!;

            return Ok(new
            {
                totalCount,
                page = page,
                pageSize = pageSize,
                data
            });

        }


        //[Authorize]
        [HttpGet("hospitals/all")]
        public async Task<IActionResult> GetAllNearby(double lat, double lng, int page = 1, int pageSize = 20)
        {
            var properties = await _context.Properties
            .Where(x => x.PropertyType == "H" && x.IsActive == true)
            .AsNoTracking()
            .ToListAsync(); // fetch all rows

            const string DefaultImage = "/uploads/images/defaults/no-image.png";
            // Get latest image per PropertyId
            var latestImages = await _context.PropertyImages
              .Where(img => !img.IsDeleted && img.IsActive && img.PropertyId.HasValue)
              .GroupBy(img => img.PropertyId)
              .Select(g => new
              {
                  PropertyId = g.Key!.Value,  // now definitely non-null
                  LatestImageUrl = g.OrderByDescending(img => img.UploadedAt)
                                    .Select(img => img.ImageUrl)
                                    .FirstOrDefault()
              })
              .ToDictionaryAsync(x => x.PropertyId, x => x.LatestImageUrl);


            var reviews = await _context.PropertyReviews
                .Where(img => !img.IsDeleted && img.IsActive)
                .GroupBy(img => img.PropertyId)
                .Select(g => new
                {
                    PropertyId = g.Key,
                    LatestImageUrl = g.OrderByDescending(img => img.CreatedAt)
                                      .Select(img => img.ReviewTextEn)
                                      .FirstOrDefault()
                }).ToDictionaryAsync(x => x.PropertyId, x => x.LatestImageUrl);

            var ratings = await _context.PropertyReviews
               .Where(img => !img.IsDeleted && img.IsActive)
               .GroupBy(img => img.PropertyId)
               .Select(g => new
               {
                   PropertyId = g.Key,
                   LatestImageUrl = g.OrderByDescending(img => img.CreatedAt)
                                     .Select(img => img.Rating)
                                     .FirstOrDefault()
               }).ToDictionaryAsync(x => x.PropertyId, x => x.LatestImageUrl);


            var total_reviews = await _context.PropertyReviews
               .Where(img => !img.IsDeleted && img.IsActive)
               .GroupBy(img => img.PropertyId)
               .Select(g => new
               {
                   PropertyId = g.Key,
                   LatestImageUrl = g.OrderByDescending(img => img.CreatedAt)
                                    .Select(img => img.ReviewTextEn).Count(),
               }).ToDictionaryAsync(x => x.PropertyId, x => x.LatestImageUrl);




            var result = properties.Select(p =>
            {
                double ToRadians(double deg) => deg * (Math.PI / 180);

                double distanceInKm = 6371 * 2 * Math.Asin(
                    Math.Sqrt(
                        Math.Pow(Math.Sin((ToRadians(p.Lat - lat)) / 2), 2) +
                        Math.Cos(ToRadians(lat)) * Math.Cos(ToRadians(p.Lat)) *
                        Math.Pow(Math.Sin((ToRadians(p.Lng - lng)) / 2), 2)
                    )
                );



                return new PropertyDto
                {
                    PropertyId = p.PropertyId,
                    OrgEduNameEn = p.OrgEduNameEn,
                    OrgEduNameKh = p.OrgEduNameKh,
                    ProvinceNameKhmer = p.ProvinceNameKhmer,
                    DistrictNameKhmer = p.DistrictNameKhmer,
                    CommuneNameKhmer = p.CommuneNameKhmer,
                    VillageNameKhmer = p.VillageNameKhmer,
                    Lat = p.Lat,
                    Lng = p.Lng,
                    IsActive = p.IsActive,
                    Address = (p.ProvinceNameKhmer ?? "") + "," +
                              (p.DistrictNameKhmer ?? "") + "," +
                              (p.CommuneNameKhmer ?? "") + "," +
                              (p.VillageNameKhmer ?? ""),
                    CreateDate = p.CreateDate,
                    PropertyType = p.PropertyType,
                    DistanceInKm = Math.Round(distanceInKm, 2),
                    ImageUrl = latestImages.TryGetValue(p.PropertyId ?? 0, out var url) ? url : DefaultImage,
                    reviews = reviews.TryGetValue(p.PropertyId ?? 0, out var review) ? review : "",
                    rating = ratings.TryGetValue(p.PropertyId ?? 0, out var rate) ? Convert.ToDouble(rate) : 0,
                    //reviews = reviews.Select(x => x.Value).FirstOrDefault(),
                    //rating = ratings.Select(x => x.Value).FirstOrDefault(),
                    totalReview = total_reviews.TryGetValue(p.PropertyId ?? 0, out var total_review) ? total_review : 0,
                };
            })
            .OrderBy(h => h.DistanceInKm);
            //.Skip((page - 1) * pageSize)
            //.Take(pageSize)
            //.ToList();


            var totalCount = result.Count();

            var data = result
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            //return result!;

            return Ok(new
            {
                totalCount,
                page = page,
                pageSize = pageSize,
                data
            });

        }


        //[Authorize]
        [HttpGet("properties_all")]
        public async Task<IActionResult> GetAllPropertyNearby(
            [FromQuery] double lat,
            [FromQuery] double lng,
            [FromQuery] int departmentId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {

            const string DefaultImage = "/uploads/images/defaults/no-image.png";

            // Ensure PropertyId types match
            var propertiesQuery = _context.Properties
                .Where(p => p.PropertyType == "H"
                 && p.IsActive == true
                 && _context.PropertySpecialists
                     .Any(ps => ps.PropertyId == p.PropertyId
                                && ps.DepartmentId == departmentId));


            var properties = await propertiesQuery.AsNoTracking().ToListAsync();

            // Fetch latest images for all properties at once
            var latestImages = await _context.PropertyImages
              .Where(img => !img.IsDeleted && img.IsActive && img.PropertyId.HasValue)
              .GroupBy(img => img.PropertyId)
              .Select(g => new
              {
                  PropertyId = g.Key!.Value,  // now definitely non-null
                  LatestImageUrl = g.OrderByDescending(img => img.UploadedAt)
                                    .Select(img => img.ImageUrl)
                                    .FirstOrDefault()
              })
              .ToDictionaryAsync(x => x.PropertyId, x => x.LatestImageUrl);

            // Fetch latest review text, latest rating, and total reviews in single call per type
            var reviewsDict = await _context.PropertyReviews
                .Where(r => !r.IsDeleted && r.IsActive)
                .GroupBy(r => r.PropertyId)
                .Select(g => new
                {
                    PropertyId = g.Key,
                    LatestReview = g.OrderByDescending(r => r.CreatedAt)
                                    .Select(r => r.ReviewTextEn)
                                    .FirstOrDefault(),
                    LatestRating = g.OrderByDescending(r => r.CreatedAt)
                                    .Select(r => r.Rating)
                                    .FirstOrDefault(),
                    TotalReviews = g.Count()
                })
                .ToDictionaryAsync(x => x.PropertyId, x => new { x.LatestReview, x.LatestRating, x.TotalReviews });

            // Map to DTO and calculate distance
            var result = properties.Select(p =>
            {
                double ToRadians(double deg) => deg * (Math.PI / 180);

                double distanceInKm = 6371 * 2 * Math.Asin(
                    Math.Sqrt(
                        Math.Pow(Math.Sin((ToRadians(p.Lat - lat)) / 2), 2) +
                        Math.Cos(ToRadians(lat)) * Math.Cos(ToRadians(p.Lat)) *
                        Math.Pow(Math.Sin((ToRadians(p.Lng - lng)) / 2), 2)
                    )
                );

                reviewsDict.TryGetValue(p.PropertyId ?? 0, out var reviewData);

                return new PropertyDto
                {
                    PropertyId = p.PropertyId,
                    OrgEduNameEn = p.OrgEduNameEn,
                    OrgEduNameKh = p.OrgEduNameKh,
                    ProvinceNameKhmer = p.ProvinceNameKhmer,
                    DistrictNameKhmer = p.DistrictNameKhmer,
                    CommuneNameKhmer = p.CommuneNameKhmer,
                    VillageNameKhmer = p.VillageNameKhmer,
                    Lat = p.Lat,
                    Lng = p.Lng,
                    IsActive = p.IsActive,
                    Address = (p.ProvinceNameKhmer ?? "") + "," +
                              (p.DistrictNameKhmer ?? "") + "," +
                              (p.CommuneNameKhmer ?? "") + "," +
                              (p.VillageNameKhmer ?? ""),
                    CreateDate = p.CreateDate,
                    PropertyType = p.PropertyType,
                    DistanceInKm = Math.Round(distanceInKm, 2),
                    ImageUrl = latestImages.TryGetValue(p.PropertyId ?? 0, out var url) ? url : DefaultImage,
                    //reviews = reviewData?.LatestReview ?? "",
                    rating = reviewData?.LatestRating ?? 0,
                    totalReview = reviewData?.TotalReviews ?? 0
                };
            })
            .OrderBy(x => x.DistanceInKm)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();


            int totalRecords = result.Count();

            var data = result
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Ok(new PagedResult1<PropertyDto>
            {
                Page = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                Data = data
            });

            //return result;


        }



        //[Authorize]
        [HttpGet("hospitals/get")]
        public async Task<IActionResult> GetProperties(
  
            [FromQuery] int? departmentId = 0,
            [FromQuery] string? search = "",
            [FromQuery] string? sortColumn = "",
            [FromQuery] string? sortDirection = "",
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20
        )
        {
            var result = await _propertyService.GetPropertiesAsync(
                departmentId, search!, sortColumn!, sortDirection!, pageNumber, pageSize);

            return Ok(result);
        }


        

        //[Authorize]
        [HttpGet("categories")]
        public async Task<ActionResult<List<Categories>>> GetAllCategories()
        {
            var categories = await _context.Departments
                .Where(c => c.is_active == true)
                .ToListAsync();

            return Ok(categories);
        }

        [HttpGet("propertyTypes")]
        public async Task<ActionResult<List<Categories>>> GetAllPropertyTypes()
        {
            var propertyTypes = await _context.PropertyTypes
                .Where(c => c.IsActive == true)
                .ToListAsync();

            return Ok(propertyTypes);
        }

        //[Authorize]
        [HttpGet("adverties")]
        public async Task<ActionResult<List<Adverties>>> GetAllAdverties()
        {
            var adverties = await _context.Adverties
                .Where(c => c.Active == true)
                .ToListAsync();

            return Ok(adverties);
        }



        //[Authorize]
        [HttpGet("hospitals")]
        public async Task<IActionResult?> GetProperty(
            [FromQuery] int? Id
        )
        {

            if (Id.HasValue) { 
              
                var working = _context.WorkingTimes
                    .Where(x => x.PropertyId == Id)
                    .Select(p => new WorkingTimesDto
                    {
                        PropertyId = p.PropertyId.ToString(),
                        active = p.active,
                        from_time = DateTime.Today.Add(p.from_time!.Value).ToString("hh:mm tt"),
                        Id = p.Id.ToString(),
                        to_time = DateTime.Today.Add(p.to_time!.Value).ToString("hh:mm tt"),
                        working_day = p.working_day,
                        working_dayKh = p.working_time,
                        working_time = p.working_time
                    })
                    .ToList();

                var property = await _context.Properties
                    .Where(p => p.PropertyId == Id)
                    .Select(p => new PropertyDetailDto
                    {
                        Id = p.PropertyId,
                        NameEn = p.OrgEduNameEn,
                        NameKh = p.OrgEduNameKh,
                        experience = "10",

                        about = p.Description,
                        patients = "0",
                        //Address = p.Address,
                        AddressKh = (p.ProvinceNameKhmer ?? "") + "," +
                              (p.DistrictNameKhmer ?? "") + "," +
                              (p.CommuneNameKhmer ?? "") + "," +
                              (p.VillageNameKhmer ?? ""),

                        AddressEn = (p.ProvinceNameKhmer ?? "") + "," +
                              (p.DistrictNameKhmer ?? "") + "," +
                              (p.CommuneNameKhmer ?? "") + "," +
                              (p.VillageNameKhmer ?? ""),

                        WorkingTimes = working.Select(x => new WorkingTimes
                        {
                            working_day = x.working_day,
                            working_time = x.from_time + " - " + x.to_time,
                        }).ToList(),


                        PropertySpecialists = _context.PropertySpecialists
                        .Where(ps => ps.PropertyId == Id)
                        .Select(ps => new PropertySpecialistsDto
                        {
                            //Id = ps.Id,
                            //DepartmentId = ps.DepartmentId,
                            DeptName = _context.Departments
                                        .Where(d => d.Id == ps.DepartmentId)
                                        .Select(d => d.name_en)          // or NameKh
                                        .FirstOrDefault(),

                            DeptNameKh = _context.Departments
                                        .Where(d => d.Id == ps.DepartmentId)
                                        .Select(d => d.name_kh)          // or NameKh
                                        .FirstOrDefault(),
                            //PropertyId = ps.PropertyId!.ToString(),
                            //CreatedAt = ps.CreatedAt,
                            //Active = ps.Active
                        })
                        .ToList(),
                        AverageRating = p.Reviews!.Any()
                            ? Math.Round(p.Reviews!.Average(r => (double)r.Rating!), 1)
                            : 0,
                        TotalReviews = p.Reviews!.Count().ToString(),
                        PropertyImages = _context.PropertyImages.Select(x => new PropertyImages
                        {
                            Id = x.Id,
                            PropertyId = x.PropertyId,
                            IsActive = x.IsActive,
                            UploadedAt = x.UploadedAt,
                            ImageUrl = x.ImageUrl
                        }).Where(x => x.PropertyId == Id && x.IsActive == true).OrderBy(x => x.UploadedAt).ToList(),
                    })
                    .FirstOrDefaultAsync();

                if (property == null)
                    return NotFound();

                return Ok(property);
            }

            return null;
        }


        [Authorize]
        [HttpGet("doctors")]
        public async Task<IActionResult?> GetDoctor(
            [FromQuery] string? profileId
        )
        {

            if (profileId != null)
            {
                var doctors = _context.Doctors
                    .Where(x => x.profileId == profileId)
                    .Select(p => new Doctors
                    {
                        Id = p.Id,
                        profileId = p.profileId,
                        userId = p.userId,
                        propertyId = p.propertyId,
                        departmentId = p.departmentId,
                        RoleId = p.RoleId

                    })
                    .FirstOrDefault();

                var working = _context.WorkingTimes
                    .Where(x => x.PropertyId == doctors!.propertyId)
                    .Select(p => new WorkingTimesDto
                    {
                        PropertyId = p.PropertyId.ToString(),
                        active = p.active,
                        from_time = DateTime.Today.Add(p.from_time!.Value).ToString("hh:mm tt"),
                        Id = p.Id.ToString(),
                        to_time = DateTime.Today.Add(p.to_time!.Value).ToString("hh:mm tt"),
                        working_day = p.working_day,
                        working_time = p.working_time
                    })
                    .ToList();

                var property = await _context.Properties
                    .Where(p => p.PropertyId == doctors!.propertyId)
                    .Select(p => new DoctorDetailDto
                    {
                        Id = p.PropertyId,
                        Name = p.OrgEduNameEn,
                        experience = "10",

                        about = p.Description,
                        patients = "0",
                        //Address = p.Address,
                        Address = p.ProvinceNameKhmer + " " + p.DistrictNameKhmer + " " + p.CommuneNameKhmer + " " + p.VillageNameKhmer,


                        WorkingTimes = working.Select(x => new WorkingTimes
                        {
                            working_day = x.working_day,
                            working_time = x.from_time + " - " + x.to_time,
                        }).ToList(),


                        doctorsDto = _context.Doctors
                            .Where(x => x.profileId == profileId)
                            .Select(p => new DoctorsDto
                            {
                                Id = p.Id,
                                profileId = p.profileId,

                                fullName = _context.Profiles.Where(d => d.Id.ToString() == p.profileId && d.is_active == true)
                                                .Select(d => d.FullName)          // or NameKh
                                                .FirstOrDefault(),
                                propertyId = p.propertyId,
                                departmentName = _context.Departments
                                                .Where(d => d.Id == p.departmentId && d.is_active == true)
                                                .Select(d => d.name_en)          // or NameKh
                                                .FirstOrDefault(),
                                departmentId = p.departmentId,
                                RoleId = p.RoleId,
                                RoleName = _context.Roles
                                                .Where(d => d.Id == p.RoleId)
                                                .Select(d => d.Name)          // or NameKh
                                                .FirstOrDefault(),
                                phoneNumber = _context.Profiles.Where(d => d.Id.ToString() == p.profileId && d.is_active == true)
                                                .Select(d => d.phone_number)          // or NameKh
                                                .FirstOrDefault(),


                                profilePic = _context.UserProfileImages
                                        .Where(i => i.UserId == doctors!.userId)
                                        .OrderByDescending(i => i.CreatedAt)
                                        .Select(i => i.ProfileImageUrl)
                                        .FirstOrDefault()
                                        ?? "/uploads/images/profiles/Default.png"

                            })
                            .FirstOrDefault(),

                        PropertySpecialists = _context.PropertySpecialists
                        .Where(ps => ps.PropertyId == doctors!.propertyId)
                        .Select(ps => new PropertySpecialistsDto
                        {
                            //Id = ps.Id,
                            //DepartmentId = ps.DepartmentId,
                            DeptName = _context.Departments
                                        .Where(d => d.Id == ps.DepartmentId)
                                        .Select(d => d.name_en)          // or NameKh
                                        .FirstOrDefault(),
                            //PropertyId = ps.PropertyId!.ToString(),
                            //CreatedAt = ps.CreatedAt,
                            //Active = ps.Active
                        })
                        .ToList(),
                        AverageRating = p.Reviews!.Any()
                            ? Math.Round(p.Reviews!.Average(r => (double)r.Rating!), 1)
                            : 0,
                        TotalReviews = p.Reviews!.Count().ToString(),
                        PropertyImages = _context.PropertyImages.Select(x => new PropertyImages
                        {
                            Id = x.Id,
                            PropertyId = x.PropertyId,
                            IsActive = x.IsActive,
                            UploadedAt = x.UploadedAt,
                            ImageUrl = x.ImageUrl
                        }).Where(x => x.PropertyId == doctors!.propertyId && x.IsActive == true).OrderBy(x => x.UploadedAt).ToList(),
                    })
                    .FirstOrDefaultAsync();

                if (property == null)
                    return NotFound();

                return Ok(property);
            }
            

            return null;
        }


        [HttpPost("upload-property")]
        public async Task<IActionResult> UploadPropertyImage([FromForm] UploadPropertyImageDto dto)
        {
            if (dto.File == null || dto.File.Length == 0)
                return BadRequest("File is required");

            //var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            //var data = _context.Users.Where(x => x.Active == true && x.Id == userIdClaim).FirstOrDefault();

            // 📁 Path: wwwroot/uploads/images/profiles
            var uploadPath = Path.Combine(
                _env.WebRootPath,
                "uploads",
                "images",
                "hospitals"
            );

            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            // 📄 File details
            var ext = Path.GetExtension(dto.File.FileName);
            var fileName = $"{dto.File.FileName}";
            var UniqueFileName = $"_{Guid.NewGuid()}{ext}";
            var fullPath = Path.Combine(uploadPath, fileName);

            // 💾 Save file
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await dto.File.CopyToAsync(stream);
            }

            // 🧾 Save to DB
            var entity = new PropertyImages
            {
                PropertyId = dto.PropertyId,
                FileName = fileName ?? "",
                UniqueFileName = UniqueFileName ?? "",
                ContentType = "image/png",
                ImageUrl = $"/uploads/images/hospitals/{fileName}",
                //FileSize = dto.File.Length.ToString(),
                //Photos = fileName,
                //FileSize = ext,
                //Size = dto.File.Length.ToString(),
                UploadedAt = DateTime.Now,
                UploadedBy = "Admin",
                IsActive = true,
                IsDeleted = false,
                ImageType = "Hospital",
            };

            _context.PropertyImages.Add(entity);
            await _context.SaveChangesAsync();


            return Ok(new DataResponse
            {
                success = true,
                message = "Succssed",
                //data = profile,
                //categories = departments,
            });
        }

        //[Authorize]
        //[HttpGet("doctors/{profileId}")]
        //public async Task<IActionResult> GetDoctors(string? profileId)
        //{
        //    var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        //    if (userIdClaim == null)
        //        return Unauthorized();

        //    var doctors = _context.Doctors
        //        .Where(x => x.profileId == profileId)
        //        .Select(p => new Doctors
        //        {
        //            Id = p.Id,
        //            profileId = p.profileId,
        //            userId = p.userId,
        //            propertyId = p.propertyId,
        //            departmentId = p.departmentId,
        //            RoleId = p.RoleId

        //        })
        //        .FirstOrDefault();

        //    var property = await _context.Properties
        //        .Where(p => p.PropertyId == doctors!.propertyId)
        //        .Select(p => new DoctorDetailDto
        //        {
        //            Id = p.PropertyId,
        //            Name = p.NameEn,
        //            experience = "10",

        //            about = p.Description,
        //            patients = "0",
        //            Address = p.Address,

        //            doctorsDto = _context.Doctors
        //        .Where(x => x.profileId == profileId)
        //        .Select(p => new DoctorsDto
        //        {
        //            Id = p.Id,
        //            profileId = p.profileId,

        //            fullName = _context.Profiles.Where(d => d.Id.ToString() == p.profileId && d.is_active == true)
        //                            .Select(d => d.FullName)          // or NameKh
        //                            .FirstOrDefault(),
        //            propertyId = p.propertyId,
        //            departmentName = _context.Departments
        //                            .Where(d => d.Id == p.departmentId && d.is_active == true)
        //                            .Select(d => d.name_en)          // or NameKh
        //                            .FirstOrDefault(),
        //            departmentId = p.departmentId,
        //            RoleId = p.RoleId,
        //            RoleName = _context.Roles
        //                            .Where(d => d.Id == p.RoleId)
        //                            .Select(d => d.Name)          // or NameKh
        //                            .FirstOrDefault(),
        //            phoneNumber = _context.Profiles.Where(d => d.Id.ToString() == p.profileId && d.is_active == true)
        //                            .Select(d => d.phone_number)          // or NameKh
        //                            .FirstOrDefault(),


        //            profilePic = _context.UserProfileImages
        //                    .Where(i => i.UserId == doctors!.userId)
        //                    .OrderByDescending(i => i.CreatedAt)
        //                    .Select(i => i.ProfileImageUrl)
        //                    .FirstOrDefault()
        //                    ?? "/uploads/images/profiles/Default.png"

        //        })
        //        .FirstOrDefault(),


        //    //WorkingTimes = working.Select(x => new WorkingTimes
        //    //{
        //    //    working_day = x.working_day,
        //    //    working_time = x.from_time + " - " + x.to_time,
        //    //}).ToList(),

        //    PropertySpecialists = _context.PropertySpecialists
        //            .Where(ps => ps.PropertyId == doctors!.propertyId)
        //            .Select(ps => new PropertySpecialistsDto
        //            {
        //                //Id = ps.Id,
        //                //DepartmentId = ps.DepartmentId,
        //                DeptName = _context.Departments
        //                            .Where(d => d.Id == ps.DepartmentId)
        //                            .Select(d => d.name_en)          // or NameKh
        //                            .FirstOrDefault(),
        //                //PropertyId = ps.PropertyId!.ToString(),
        //                //CreatedAt = ps.CreatedAt,
        //                //Active = ps.Active
        //            })
        //            .ToList(),
        //            AverageRating = p.Reviews!.Any()
        //                ? Math.Round(p.Reviews!.Average(r => (double)r.Rating!), 1)
        //                : 0,
        //            TotalReviews = p.Reviews!.Count().ToString(),
        //            PropertyImages = _context.PropertyImages.Select(x => new PropertyImages
        //            {
        //                Id = x.Id,
        //                PropertyId = x.PropertyId,
        //                IsActive = x.IsActive,
        //                UploadedAt = x.UploadedAt,
        //                ImageUrl = x.ImageUrl
        //            }).Where(x => x.PropertyId == doctors!.propertyId && x.IsActive == true).OrderBy(x => x.UploadedAt).ToList(),

        //        })
        //        .FirstOrDefaultAsync();

        //    if (property == null)
        //        return NotFound();

        //    return Ok(property);
        //}


        // Top 3 nearest hospitals
        //[Authorize]
        //[HttpGet("hospitals/top3")]
        //public async Task<List<PropertyDto>> GetTopNearby(double lat, double lng)
        //{

        //    var sql = @"
        //    SELECT TOP 3 PropertyId, NameEn, Address, Latitude, Longitude, IsActive, NameKh, rating, reviews,
        //           CreatedAt, PropertyType,
        //           Location.STDistance(geography::Point(@lat, @lng, 4326)) / 100 AS DistanceInKm
        //    FROM Properties
        //    ORDER BY DistanceInKm";

        //    var hospitals = await _context.Properties
        //        .FromSqlRaw(sql,
        //            new SqlParameter("@lat", lat),
        //            new SqlParameter("@lng", lng))
        //        .Select(h => new PropertyDto
        //        {
        //            PropertyId = h.PropertyId,
        //            NameEn = h.NameEn,
        //            Address = h.Address,
        //            Latitude = h.Latitude,
        //            Longitude = h.Longitude,
        //            IsActive = h.IsActive,
        //            NameKh = h.NameKh,
        //            rating = h.rating,
        //            reviews = h.reviews,
        //            CreatedAt = h.CreatedAt,
        //            PropertyType = h.PropertyType,
        //            DistanceInKm = h.DistanceInKm
        //        })
        //        .ToListAsync();
        //    //var point = SqlGeography.Point(lat, lng, 4326);

        //    //var hospitals = await _context.Properties
        //    //    .Select(h => new PropertyDto
        //    //    {
        //    //        PropertyId = h.PropertyId,
        //    //        NameEn = h.NameEn,
        //    //        Address = h.Address,
        //    //        Latitude = h.Latitude,
        //    //        Longitude = h.Longitude,
        //    //        DistanceInKm = (double)h.Location!.STDistance(point) / 1000
        //    //    })
        //    //    .OrderBy(h => h.DistanceInKm)
        //    //    .Take(3)
        //    //    .Where(x => x.PropertyType == "Hospital" && x.IsActive == true)
        //    //    .ToListAsync();

        //    return hospitals!;
        //}

        //// All hospitals sorted by distance
        //[Authorize]
        //[HttpGet("hospitals/all")]
        //public async Task<List<PropertyDto>> GetAllNearby(double lat, double lng)
        //{
        //    var point = SqlGeography.Point(lat, lng, 4326);

        //    var hospitals = await _context.Properties
        //        .Select(h => new PropertyDto
        //        {
        //            PropertyId = h.PropertyId,
        //            NameEn = h.NameEn,
        //            Address = h.Address,
        //            Latitude = h.Latitude,
        //            Longitude = h.Longitude,
        //            DistanceInKm = (double)h.Location!.STDistance(point) / 1000
        //        })
        //        .OrderBy(h => h.DistanceInKm)
        //        .Where(x => x.PropertyType == "Hospital" && x.IsActive == true)
        //        .ToListAsync();

        //    return hospitals!;
        //}

        //[Authorize]
        //[HttpGet("nearby")]
        //public async Task<IActionResult> GetNearbyHospitals(double lat, double lng, double radiusKm = 2)
        //{
        //    var hospitals = await _context.Properties.ToListAsync();

        //    var nearbyHospitals = hospitals
        //        .Select(h => new PropertyDto
        //        {
        //            PropertyId = h.PropertyId,
        //            NameEn = h.NameEn,
        //            Address = h.Address,
        //            Latitude = h.Latitude,
        //            Longitude = h.Longitude,
        //            DistanceInKm = GetDistance(lat, lng, h.Latitude, h.Longitude)
        //        })
        //        .Where(h => h.DistanceInKm <= radiusKm)
        //        .OrderBy(h => h.DistanceInKm)
        //        .ToList();

        //    return Ok(nearbyHospitals);
        //}

        // Haversine formula to calculate distance
        //private double GetDistance(double lat1, double lon1, double lat2, double lon2)
        //{
        //    var R = 6371; // Radius of earth in km
        //    var dLat = ToRadians(lat2 - lat1);
        //    var dLon = ToRadians(lon2 - lon1);
        //    var a =
        //        Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
        //        Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
        //        Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        //    var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        //    return R * c;
        //}

        //private double ToRadians(double deg) => deg * (Math.PI / 180);



        //[Authorize]
        //[HttpGet("hospital_nearby")]
        //public async Task<IActionResult> GetNearbyHospitals(double lat, double lon, double radius = 5)
        //{
        //    var userLocation = $"POINT({lon} {lat})";

        //    var hospitals = await _context.Properties
        //        .FromSqlRaw(@"
        //    SELECT 
        //        h.PropertyId,
        //        h.NameEn,
        //        h.NameKh,
        //        h.PropertyType,
        //        h.Address,
        //        h.Latitude,
        //        h.Longitude,
        //        h.distance,
        //        h.reviews,
        //        h.CreatedAt,
        //        h.IsActive,
        //        ISNULL(h.Location.STDistance(geography::STPointFromText({0}, 4326)) / 1000, 0) AS DistanceKm
        //    FROM Properties h
        //", userLocation)
        //        .AsNoTracking()
        //        .ToListAsync();

        //    var sorted = hospitals
        //        .OrderBy(h => h.DistanceKm ?? double.MaxValue)
        //        .ToList();

        //    return Ok(sorted);
        //}


        //    [Authorize]
        //    [HttpGet("hospital_nearby")]
        //    public async Task<IActionResult> GetNearbyHospitals(double lat, double lon, double radius = 5)
        //    {
        //        var userLocation = $"POINT({lon} {lat})";

        //        var hospitals = await _context.Properties
        //.FromSqlRaw(@"
        //    SELECT 
        //        h.PropertyId,
        //        h.NameEn,
        //        h.NameKh,
        //        h.PropertyType,
        //        h.Address,
        //        h.Latitude,
        //        h.Longitude,
        //        h.CreatedAt,
        //        h.IsActive,
        //        h.Location.STDistance(geography::STPointFromText({0}, 4326)) / 1000 AS DistanceKm
        //    FROM Properties h
        //", userLocation)
        //.Select(h => new {
        //    h.PropertyId,
        //    h.NameEn,
        //    h.DistanceKm
        //})
        //.ToListAsync();

        //        if (hospitals == null || hospitals.Count == 0)
        //            return Ok(new { message = "No nearby hospitals found." });

        //        var sorted = hospitals
        //            //.Where(h => h.DistanceKm.HasValue)
        //            .OrderBy(h => h.DistanceKm!.Value)
        //            .ToList();

        //        return Ok(sorted);
        //    }


        //    //[Authorize]
        //    //[HttpGet("hospital_nearby")]
        //    //public async Task<IActionResult> GetNearbyHospitals(double lat, double lon, double radius = 5)
        //    //{
        //    //    try
        //    //    {
        //    //        var userLocation = $"POINT({lon} {lat})";

        //    //        // Query: compute DistanceKm using SQL Server geography STDistance
        //    //        var hospitals = await _context.Properties
        //    //            .FromSqlRaw(@"
        //    //        SELECT 
        //    //            h.*, 
        //    //            h.Location.STDistance(geography::STPointFromText({0}, 4326)) / 1000 AS DistanceKm
        //    //        FROM Properties h
        //    //        WHERE h.Location.STDistance(geography::STPointFromText({0}, 4326)) <= {1} * 1000
        //    //    ", userLocation, radius)
        //    //            .AsNoTracking()
        //    //            .ToListAsync();

        //    //        // Sort in memory (EF can’t translate DistanceKm)
        //    //        var sorted = hospitals
        //    //            .Where(h => h.DistanceKm.HasValue)
        //    //            .OrderBy(h => h.DistanceKm!.Value)
        //    //            .ToList();

        //    //        return Ok(sorted);
        //    //    }
        //    //    catch (Exception ex)
        //    //    {
        //    //        return StatusCode(500, $"Internal server error: {ex.Message}");
        //    //    }
        //    //}



        //// GET api/properties?search=someText
        //[HttpGet("search-property")]
        //public async Task<IActionResult> GetProperties([FromQuery] string search)
        //{
        //    var query = _context.Properties.AsQueryable();

        //    if (!string.IsNullOrEmpty(search))
        //    {
        //        // Filter by Khmer or English name
        //        query = query.Where(p =>
        //            EF.Functions.Like(
        //                EF.Functions.Collate(p.OrgEduNameKh ?? "", "Khmer_100_CI_AS"),
        //                $"%{search}%"
        //            )
        //            ||
        //            EF.Functions.Like(
        //                EF.Functions.Collate(p.OrgEduNameEn ?? "", "Khmer_100_CI_AS"),
        //                $"%{search}%"
        //            )
        //         );
        //    }

        //    var result = await query
        //        .Select(p => new
        //        {
        //            p.PropertyId,
        //            p.OrgEduNameKh,
        //            p.OrgEduNameEn,
        //        })
        //        .Take(50)
        //        .ToListAsync();

        //    //var totalCount = result.Count();
        //    var data = result;
        //    //.Skip((page - 1) * pageSize)
        //    //    .Take(pageSize)
        //    //    .ToList();

        //    //return result!;

        //    return Ok(new
        //    {
        //        //totalCount,
        //        //page = page,
        //        //pageSize = pageSize,
        //        data
        //    });


        //    //return Ok(result);
        //}

        [HttpGet("search-property")]
        public async Task<IActionResult> SearchProperty([FromQuery] string? search)
        {
            // Get all properties
            var query = _context.Properties.Where(x => x.IsActive == true && x.IsDelete == false).AsQueryable();

            // Apply filter only if search is not null/empty
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p =>
                     EF.Functions.Like(
                         EF.Functions.Collate(p.OrgEduNameKh ?? "", "Khmer_100_CI_AS"),
                         $"%{search}%"
                     )
                     ||
                     EF.Functions.Like(
                         EF.Functions.Collate(p.OrgEduNameEn ?? "", "Khmer_100_CI_AS"),
                         $"%{search}%"
                     )
                  );
            }

            var result = await query
                .Select(p => new 
                {
                    p.PropertyId,
                    p.OrgEduNameKh,
                    p.OrgEduNameEn,
                    p.ProvinceNameEn,
                    p.ProvinceNameKhmer,
                    p.DistrictNameEn,
                    p.DistrictNameKhmer,
                    p.CommuneNameEn,
                    p.CommuneNameKhmer,
                    p.VillageNameEn,
                    p.VillageNameKhmer,
                    p.PropertyType
                })
                //.Take(50) // optional limit
                .ToListAsync();

            var data = result;

            return Ok(new
            {
                //totalCount,
                //page = page,
                //pageSize = pageSize,
                data
            });

        }

        [Authorize]
        [HttpGet("devices")]
        public async Task<ActionResult<IEnumerable<Devices>>> GetDevices()
        {
            // 1. Get UserId from JWT token
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                         ?? User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

            var devices = await _context.Devices.Where(x => x.UserId == userId && x.is_active == true)
                .OrderByDescending(d => d.created_at) // or d.CreatedAt if you prefer
                .ToListAsync();

            return Ok(new
            {
                data = devices
            });

            //return Ok(devices);
        }


        [HttpPost("add-property")]
        public async Task<IActionResult> AddProperty([FromBody] CreatePropertyRequest request)
        {
            if (request == null) return BadRequest("Invalid data");

            var property = new HealthCare.Models.Property
            {
                OrgEduCode = 0,
                OrgEduId =0,
                OrgEduTypeId = 216,
                OrgId = 13,
                OrgEduNameKh = request.org_edu_name_kh,
                OrgEduNameEn = request.org_edu_name_en,
                ProvinceCode = request.province_code,
                ProvinceNameEn = request.province_name_en,
                ProvinceNameKhmer = request.province_name_khmer,
                PropertyType = request.PropertyType,
                DistrictCode = request.district_code,
                DistrictNameEn = request.district_name_en,
                DistrictNameKhmer = request.district_name_khmer,
                CommuneCode = request.commune_code,
                CommuneNameEn = request.commune_name_en,
                CommuneNameKhmer = request.commune_name_khmer,
                VillageCode = request.village_code,
                VillageNameEn = request.village_name_en,
                VillageNameKhmer = request.village_name_khmer,
                Lat = request.lat,
                Lng = request.lng,
                Location = _geometryFactory.CreatePoint(new Coordinate(request.lng, request.lat)), // lng first
                Description = request.Description,
                StartYear = request.StartYear,
                BuildingTotal = 0,
                ClassTotal = 0,
                Rating = 0,
                RequestRoom = 0,
                CreateDate = DateTime.UtcNow,
                IsActive = true,
                IsDelete = false
            };

            _context.Properties.Add(property);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Property added successfully", propertyId = property.PropertyId });
        }

        [HttpPost("replace-specialists")]
        public async Task<IActionResult> ReplaceSpecialists([FromBody] UpdatePropertySpecialistsRequest request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1️⃣ Check property exists
                var propertyExists = await _context.Properties
                    .AnyAsync(x => x.PropertyId == request.PropertyId);

                if (!propertyExists)
                    return NotFound("Property not found");

                // 2️⃣ Remove old specialists
                var oldSpecialists = _context.PropertySpecialists
                    .Where(x => x.PropertyId == request.PropertyId);

                _context.PropertySpecialists.RemoveRange(oldSpecialists);
                await _context.SaveChangesAsync();

                // 3️⃣ Insert new specialists
                var insertedList = new List<PropertySpecialists>();

                foreach (var deptId in request.DepartmentIds.Distinct())
                {
                    var specialist = new PropertySpecialists
                    {
                        PropertyId = request.PropertyId,
                        DepartmentId = deptId,
                        CreatedAt = DateTime.UtcNow,
                        Active = true
                    };

                    _context.PropertySpecialists.Add(specialist);
                    insertedList.Add(specialist);
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                // 4️⃣ Return data to Flutter
                return Ok(new
                {
                    message = "Specialists updated successfully",
                    propertyId = request.PropertyId,
                    total = insertedList.Count,
                    data = insertedList.Select(x => new
                    {
                        x.Id,
                        x.DepartmentId,
                        x.PropertyId,
                        x.CreatedAt,
                        x.Active
                    })
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, ex.Message);
            }
        }


        [HttpGet("specialists")]
        public async Task<IActionResult> GetByPropertySpecialists(long? propertyId)
        {
            var data = await _context.PropertySpecialists
                .Where(x => x.PropertyId == propertyId && x.Active == true)
                .Select(x => x.DepartmentId)
                .ToListAsync();

            return Ok(data);
        }


    }
}

