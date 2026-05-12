using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using HealthCare.Controllers.Models;
using HealthCare.Models;
using HealthCare.Models.auth;
using HealthCare.Models.Context;
using HealthCare.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HealthCare
{
    [ApiController]
    [Route("api/[controller]")]
    public class RatedController : ControllerBase
    {

        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _config;
        private readonly ApplicationDbContext _context;

        public RatedController(UserManager<User> userManager, IConfiguration config, RoleManager<IdentityRole> roleManager, ApplicationDbContext context, IPropertyService propertyService)
        {
            _userManager = userManager;
            _config = config;
            _roleManager = roleManager;
            _context = context;
        }


        [Authorize]
        [HttpPost("add-review")]
        public async Task<IActionResult> AddReview([FromBody] ReviewDto dto)
        {

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            // Check if user already reviewed this property
            var existed = await _context.PropertyReviews
                .AnyAsync(x => x.PropertyId == dto.propertyId && x.UserId == userIdClaim && x.IsActive == true && x.IsDeleted == false);

        

            var review = new PropertyReview
            {
                PropertyId = dto.propertyId ?? 0,
                UserId = userIdClaim,
                Rating = dto.Rating,
                ReviewTextEn = dto.Comment,
                //ReviewTextKh = dto.ReviewTextKh,
                DoctorId = 0,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                IsDeleted = false
            };


            if (existed)
            {
                return Ok(new { message = "You already reviewed this", code = 101 });
            }


            _context.PropertyReviews.Add(review);
            await _context.SaveChangesAsync();

            var property = await _context.PropertyReviews.Where(p => p.PropertyId == review.PropertyId && p.Id == review.Id && p.IsActive == true && p.IsDeleted == false).Select(r => new ReviewDto
            {
                Id = r.Id,
                propertyId = review.PropertyId,
                Rating = (double)r.Rating!.Value,
                Comment = r.ReviewTextEn,
                createdAt = r.CreatedAt,
                date = r.CreatedAt.ToString("MMM dd, yyyy", CultureInfo.InvariantCulture),
                UserId = _context.Users.Where(x => x.Active == true && x.Id == r.UserId).Select(x => x.Id).First(),
                UserName = _context.Users.Where(x => x.Active == true && x.Id == r.UserId).Select(x => x.FullName).First(),
                UserPhoto = _context.UserProfileImages
                            .Where(i => i.UserId == r.UserId)
                            .OrderByDescending(i => i.CreatedAt)
                            .Select(i => i.ProfileImageUrl)
                            .FirstOrDefault()
                            ?? "/uploads/images/profiles/Default.png"

            }).ToListAsync();


            return Ok(new { message = "Review added successfully", reviewId = property });
        }


        [HttpGet("review/{propertyId}")]
        public async Task<IActionResult> GetPropertyReviews(int propertyId, int take = 3)
        {

            var property = await _context.PropertyReviews.Where(p => p.PropertyId == propertyId && p.IsActive == true && p.IsDeleted == false).Select(r => new ReviewDto {
                Id = r.Id,
                propertyId = propertyId,
                Rating = (double)r.Rating!.Value,
                Comment = r.ReviewTextEn,
                createdAt = r.CreatedAt,
                date = r.CreatedAt.ToString("MMM dd, yyyy", CultureInfo.InvariantCulture),
                UserId = _context.Users.Where(x => x.Active == true && x.Id == r.UserId).Select(x => x.Id).First(),
                UserName = _context.Users.Where(x => x.Active == true && x.Id == r.UserId).Select(x => x.FullName).First(),
                UserPhoto = _context.UserProfileImages
                            .Where(i => i.UserId == r.UserId)
                            .OrderByDescending(i => i.CreatedAt)
                            .Select(i => i.ProfileImageUrl)
                            .FirstOrDefault()
                            ?? "/uploads/images/profiles/Default.png"

            }).OrderByDescending(r => r.createdAt).Take(take).ToListAsync();

         

            return Ok(property);
        }

        [HttpGet("reviews/{profileId}")]
        public async Task<IActionResult> GetProReviews(String? profileId, int take = 3)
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

            var property = await _context.PropertyReviews.Where(p => p.PropertyId == doctors!.propertyId && p.IsActive == true && p.IsDeleted == false).Select(r => new ReviewDto
            {
                Id = r.Id,
                propertyId = doctors!.propertyId,
                Rating = (double)r.Rating!.Value,
                Comment = r.ReviewTextEn,
                createdAt = r.CreatedAt,
                date = r.CreatedAt.ToString("MMM dd, yyyy", CultureInfo.InvariantCulture),
                UserId = _context.Users.Where(x => x.Active == true && x.Id == r.UserId).Select(x => x.Id).First(),
                UserName = _context.Users.Where(x => x.Active == true && x.Id == r.UserId).Select(x => x.FullName).First(),
                UserPhoto = _context.UserProfileImages
                            .Where(i => i.UserId == r.UserId)
                            .OrderByDescending(i => i.CreatedAt)
                            .Select(i => i.ProfileImageUrl)
                            .FirstOrDefault()
                            ?? "/uploads/images/profiles/Default.png"

            }).OrderByDescending(r => r.createdAt).Take(take).ToListAsync();



            return Ok(property);
        }


        [HttpGet("reviews")]
        public async Task<IActionResult> GetReviews(
           [FromQuery] int propertyId,
           [FromQuery] int page = 1,
           [FromQuery] int pageSize = 20,
           [FromQuery] string sort = "latest",
           [FromQuery] string? filterMonth = null
        )  
        {

            var query = _context.PropertyReviews.Where(p => p.PropertyId == propertyId && p.IsActive== true && p.IsDeleted == false).Select(r => new ReviewDto
            {
                Id = r.Id,
                propertyId = propertyId,
                Rating = (double)r.Rating!.Value,
                Comment = r.ReviewTextEn,
                createdAt = r.CreatedAt,

                date = r.CreatedAt.ToString("MMM dd, yyyy", CultureInfo.InvariantCulture),
                UserId = _context.Users.Where(x => x.Active == true && x.Id == r.UserId).Select(x => x.Id).First(),
                UserName = _context.Users.Where(x => x.Active == true && x.Id == r.UserId).Select(x => x.FullName).First(),
                UserPhoto = _context.UserProfileImages
                           .Where(i => i.UserId == r.UserId)
                           .OrderByDescending(i => i.CreatedAt)
                           .Select(i => i.ProfileImageUrl)
                           .FirstOrDefault()
                           ?? "/uploads/images/profiles/Default.png"

            });

            DateTime monthStart;
            DateTime monthEnd;

            if (!string.IsNullOrEmpty(filterMonth))
            {
                // filterMonth format: "YYYY-MM"
                var parts = filterMonth.Split('-');
                int year = int.Parse(parts[0]);
                int month = int.Parse(parts[1]);

                monthStart = new DateTime(year, month, 1);
                monthEnd = monthStart.AddMonths(1).AddSeconds(-1);
            }
            else
            {
                // Default : current month
                var now = DateTime.UtcNow;
                monthStart = new DateTime(now.Year, now.Month, 1);
                monthEnd = monthStart.AddMonths(1).AddSeconds(-1);
            }

            // Apply month filter
            query = query.Where(r => r.createdAt >= monthStart && r.createdAt <= monthEnd);


            // Apply sorting
            query = sort.ToLower() switch
            {
                "oldest" => query.OrderBy(r => r.createdAt),
                "highest" => query.OrderByDescending(r => r.Rating),
                "lowest" => query.OrderBy(r => r.Rating),
                _ => query.OrderByDescending(r => r.createdAt),
            };

            int totalRecords = await query.CountAsync();

            var data = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new PagedResult1<ReviewDto>
            {
                Page = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                Data = data
            });

        }

        [Authorize]
        [HttpDelete("delete-review/{id}")]
        public async Task<IActionResult> DeleteReview(long? id)
        {
            // Get the user ID from the JWT token
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized();


            // Find the review by reviewId
            var review = await _context.PropertyReviews.Where(x => x.Id == id && x.IsActive == true).FirstOrDefaultAsync();
            if (review == null) return NotFound("Review not found.");

            // Check if the user is the owner
            if (review.UserId != userIdClaim)
            {
                return Unauthorized(new ErrorResponse
                {
                    Code = "INVALID_OWNER",
                    Message = "This reviews cannot remove it.",
                    Error_Code = 09
                });
            }
               

            review.IsActive = false;
            review.IsDeleted = true;
            review.DeletedAt = DateTime.UtcNow;

            _context.PropertyReviews.Update(review);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Review deleted successfully", reviewId = review.Id });
           
        }

        [Authorize]
        [HttpPost("edit-review/{id}")]
        public async Task<IActionResult> EditReview([FromBody] EditPropertyReviewDto updatedReview, long? id)
        {
            // Get the user ID from the JWT token
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized();


            // Find the review by reviewId
            var review = await _context.PropertyReviews.Where(x => x.Id == id && x.IsActive == true).FirstOrDefaultAsync();
            if (review == null) return NotFound("Review not found.");

            // Check if the user is the owner
            if (review.UserId != userIdClaim)
            {
                return Unauthorized(new ErrorResponse
                {
                    Code = "INVALID_OWNER",
                    Message = "This reviews cannot edit it.",
                    Error_Code = 09
                });
            }

            // Update fields
            review.Rating = updatedReview.Rating;
            review.ReviewTextEn = updatedReview.ReviewTextEn;
            review.UpdatedAt = DateTime.UtcNow;

            _context.PropertyReviews.Update(review);
            await _context.SaveChangesAsync();

            //return Ok(review);
            return Ok(new { message = "Review edit successfully", reviewId = review.Id });
        }




    }
}

