using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using HealthCare.Controllers.Models;
using HealthCare.Models.auth;
using HealthCare.Models.Context;
using HealthCare.Models.response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json.Linq;
using Microsoft.AspNetCore.Http;
using HealthCare.Models;
using System.Linq.Dynamic.Core.Tokenizer;
using Microsoft.OpenApi.Services;
using HealthCare.Models.request;
using System.Drawing.Printing;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HealthCare.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfileController : ControllerBase
    {

        private readonly UserManager<User> _userManager;
        private readonly IConfiguration _config;
        private readonly ApplicationDbContext _context;
        //private readonly IWebHostEnvironment _env;
        private readonly IWebHostEnvironment _env;

        public ProfileController(UserManager<User> userManager, IConfiguration config, ApplicationDbContext context, IWebHostEnvironment env)
        {
            _userManager = userManager;
            _config = config;
            _context = context;
            _env = env;
        }



        [Authorize]
        [HttpGet("get")]
        public async Task<IActionResult> GetProfile()
        {
            // 1. Get UserId from JWT token
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                         ?? User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;



            if (string.IsNullOrEmpty(userId))
                return Unauthorized("Invalid token.");

            var profile = await _context.ProfileResponse
            .FromSqlRaw($"SELECT * FROM vw_UserProfile WHERE Id = '{userId}'")
            .FirstOrDefaultAsync();

            //var departments = await _context.Departments.Where(x => x.is_active == true).Take(4).ToListAsync();

            //if (profile == null) {
            //    return Unauthorized(new ErrorResponse
            //    {
            //        Code = "NOT_FOUND",
            //        Message = "Profile not found.",
            //        Error_Code = 04

            //    });
            //}

            return Ok(new DataResponse
            {
                success = true,
                message = "Succssed",
                data = profile,
                //categories = departments,
            });

        }



        [Authorize]
        [HttpGet("upcoming_schedules")]
        public async Task<IActionResult> GetUpcoming()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized();

            var now = DateTime.Now;
            var today = now.Date;
            var currentTime = now.TimeOfDay;

            var upcoming = await _context.ScheduleDtoViews
            .Where(s => s.BookedByUserId == "79fa3c04-3015-4de5-a948-d20b53c734ed").ToListAsync();
            //.Where(s => s.BookedByUserId == userIdClaim).ToListAsync();
            //&& s.AppointDate.HasValue)
            //.ToListAsync())
            //.Where(s => s.AppointDate!.Value.Date + s.AppointTime > now)
            //.OrderBy(s => s.AppointDate)
            //.ThenBy(s => s.AppointTime)
            //.ToList();


            return Ok(new
            {
                data = upcoming,
                total = upcoming.Count(),
                message = "Success",
                status = true,
                code = 209
            });
        }


        [Authorize]
        [HttpGet("doctor_schedules")]
        public async Task<IActionResult> GetDoctorSchedules()
        {

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized();

            var now = DateTime.Now;
            var today = now.Date;
            var currentTime = now.TimeOfDay;

            var upcoming = (await _context.ScheduleDoctors
            .Where(s => s.StatusBy == userIdClaim)
            .ToListAsync())
            .OrderBy(s => s.AppointDate)
            .ThenBy(s => s.AppointTime)
            .ToList();


            return Ok(new
            {
                data = upcoming,
                total = upcoming.Count(),
                message = "Success",
                status = true,
                code = 209
            });

        }




        [HttpGet("search")]
        public async Task<IActionResult> Search(string keyword)
        {
            //var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            //if (userIdClaim == null)
            //    return Unauthorized();

            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest("Query cannot be empty.");


            var results = await _context.SearchResults
                .Where(x =>
                    EF.Functions.Like(
                        EF.Functions.Collate(x.NameKh ?? "", "Khmer_100_CI_AS"),
                        $"%{keyword}%"
                    )
                    ||
                    EF.Functions.Like(
                        EF.Functions.Collate(x.NameEn ?? "", "Khmer_100_CI_AS"),
                        $"%{keyword}%"
                    )
                    ||
                    EF.Functions.Like(
                        EF.Functions.Collate(x.Address ?? "", "Khmer_100_CI_AS"),
                        $"%{keyword}%"
                    )
                    ||
                    EF.Functions.Like(
                        EF.Functions.Collate(x.DeptName ?? "", "Khmer_100_CI_AS"),
                        $"%{keyword}%"
                    )
                )
                //.OrderByDescending(x => x.Id)
                .Take(30)
                .ToListAsync();


            //var results = await _context.SearchResults
            //    .Where(
            //        x => EF.Functions.Like(x.NameKh!, $"N%{keyword}%") ||
            //        EF.Functions.Like(x.NameEn!, $"%{keyword}%")
            //        //||
            //        //EF.Functions.Like(x.NameEn!, $"%{keyword}%")
            //    ).Take(20)
            //    .ToListAsync();

            //var results = await _context.SearchResults
            //.Where(x =>
            //    EF.Functions.Like(x.NameEn ?? "", $"%{keyword}%") ||
            //    EF.Functions.Like(x.NameKh ?? "", $"%{keyword}%") ||
            //    EF.Functions.Like(x.Address ?? "", $"%{keyword}%") ||
            //    EF.Functions.Like(x.RoleOrDepartment ?? "", $"%{keyword}%") ||
            //    EF.Functions.Like(x.DeptName ?? "", $"%{keyword}%")
            //)
            //.OrderByDescending(x => x.Id)
            //.Take(20)
            //.ToListAsync();


            return Ok(results);
        }

        [Authorize]
        [HttpGet("suggestions")]
        public async Task<IActionResult> GetSuggestions(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return Ok(new List<string>());

            var suggestions = await _context.SearchResults
                .Where(x => x.NameEn!.Contains(keyword))
                .Select(x => x.NameEn)
                .Take(5)
                .ToListAsync();

            return Ok(suggestions);
        }

        [Authorize]
        [HttpGet("history")]
        public async Task<IActionResult> GetHistory()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized();

            var history = await _context.SearchHistories
                .Where(x => x.UserId == userIdClaim && x.IsActive == true && x.IsDeleted == false)
                .OrderByDescending(x => x.CreatedAt)
                .Take(20)
                .Select(x => new {
                    x.Id,
                    x.UserId,
                    x.Keyword,
                    CreatedAt = x.CreatedAt.HasValue
                    ? x.CreatedAt.Value.ToLocalTime()
                                       .ToString("yyyy-MMM-dd hh:mm tt")
                    : ""
                })
                .ToListAsync();

            return Ok(history);
        }

        [Authorize]
        [HttpGet("all_history")]
        public async Task<IActionResult> GetAllHistories()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized();

            var history = await _context.SearchHistories
                .Where(x => x.UserId == userIdClaim && x.IsActive == true && x.IsDeleted == false)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new {
                    x.Id,
                    x.UserId,
                    x.Keyword,
                    CreatedAt = x.CreatedAt.HasValue
                    ? x.CreatedAt.Value.ToLocalTime().ToString("yyyy-MMM-dd hh:mm tt")
                    : ""
                })
                .ToListAsync();

            return Ok(history);
        }

        [Authorize]
        [HttpPost("history")]
        public async Task<IActionResult> AddHistory([FromBody] SearchHistoryDto dto)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) {
                return Unauthorized();
            }

            if (string.IsNullOrEmpty(dto.Keyword))
                return Ok();

            var history = new SearchHistory
            {
                UserId = userIdClaim,
                Keyword = dto.Keyword,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                IsDeleted = false,
            };

            _context.SearchHistories.Add(history);
            await _context.SaveChangesAsync();

            return Ok(history);
        }

        [Authorize]
        [HttpDelete("history")]
        public async Task<IActionResult> ClearHistory()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized();

            var records = await _context.SearchHistories
                .Where(x => x.UserId == userIdClaim && x.IsActive == true && x.IsDeleted == false)
                .ToListAsync();

            foreach (var item in records)
            {
                item.IsDeleted = true;  // Soft delete
                item.IsActive = false;
                item.DeletedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = "History cleared (soft delete)" });
        }

        [Authorize]
        [HttpDelete("history/{id}")]
        public async Task<IActionResult> ClearOne(int id)
        {
            var item = await _context.SearchHistories.FindAsync(id);

            if (item == null)
                return NotFound(new { message = "Not found" });

            item.IsDeleted = true;
            item.IsActive = false;
            item.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Ok(new { message = "History item cleared" });
        }


        [Authorize(Roles = "doctor")]
        [HttpGet("doctor")]
        public IActionResult AdminOnly() => Ok("Welcome Doctor 👑");


        [Authorize]
        [HttpPost("update")]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserProfileDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
         

            var user = await _userManager.FindByIdAsync(userIdClaim);

            if (user == null)
                return NotFound("User not found");

            // Update properties
            user.FullName = model.FirstName + " " + model.LastName ?? user.FullName;
 

            var result = await _userManager.UpdateAsync(user);


            var profiles = await _context.Profiles.FindAsync(model.Id);

            if (profiles == null)
                return NotFound("Profile not found");

            profiles.FullName = model.FirstName + " " + model.LastName;
            profiles.FirstName = model.FirstName;
            profiles.LastName = model.LastName;
            profiles.Sex = model.Sex;
            profiles.kilo = model.Kilo;
            profiles.nssf_nmber = model.nssf_number;
            profiles.is_active = true;
            profiles.updated_at = DateTime.Now;
            _context.Profiles.Update(profiles);

            await _context.SaveChangesAsync();


            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(new { message = "Profile updated successfully", code = 208 });
        }

        [Authorize]
        [HttpPost("update_phone")]
        public async Task<IActionResult> UpdatePhoneNumber([FromBody] UpdatePhoneDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;


            var user = await _userManager.FindByIdAsync(userIdClaim);

            var data = new DataChange
            {
                UserId = userIdClaim,
                Old = user.PhoneNumber,
                New = model.phoneNumber,
                Note = model.Note,
                Date = DateTime.Now,
            };

            _context.DataChanges.Add(data);

            if (user == null)
                return NotFound("User not found");

            // Update properties
            user.PhoneNumber = model.phoneNumber;


            var result = await _userManager.UpdateAsync(user);

            var profile_id = _context.Profiles.Where(x => x.UserId == userIdClaim && x.is_active == true).Select(x => x.Id).First();

            var profiles = await _context.Profiles.FindAsync(profile_id);

            if (profiles == null)
                return NotFound("Profile not found");

            profiles.phone_number = model.phoneNumber;

            profiles.updated_at = DateTime.Now;


         
            //await _context.SaveChangesAsync();


            _context.Profiles.Update(profiles);

            await _context.SaveChangesAsync();

            

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(new { message = "Phone Number updated successfully", code = 209 });
        }


        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequest model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized();

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound("User not found");

            var result = await _userManager.ChangePasswordAsync(
                user,
                model.OldPassword,
                model.NewPassword
            );

            if (!result.Succeeded) {

                return Ok(new { message = "Incorrect password.", code = 201, status = false });

            }
            //return BadRequest(result.Errors);

            return Ok(new { message = "Password changed successfully", code = 210, status = true });
            
        }

        [Authorize]
        [HttpPost("upload-profile")]
        public async Task<IActionResult> UploadProfileImage([FromForm] UploadProfileImageDto dto)
        {
            if (dto.File == null || dto.File.Length == 0)
                return BadRequest("File is required");

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var data = _context.Users.Where(x => x.Active == true && x.Id == userIdClaim).FirstOrDefault();

            // 📁 Path: wwwroot/uploads/images/profiles
            var uploadPath = Path.Combine(
                _env.WebRootPath,
                "uploads",
                "images",
                "profiles"
            );

            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            // 📄 File details
            var ext = Path.GetExtension(dto.File.FileName);
            var fileName = $"{userIdClaim}_{Guid.NewGuid()}{ext}";
            var fullPath = Path.Combine(uploadPath, fileName);

            // 💾 Save file
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await dto.File.CopyToAsync(stream);
            }

            // 🧾 Save to DB
            var entity = new UserProfileImages
            {
                FullName = data!.FullName ?? "",
                UserName = data!.UserName ?? "",
                UserId = userIdClaim ?? "",
                ProfileImageUrl = $"uploads/images/profiles/{fileName}",
                Photos = fileName,
                Ext = ext,
                Size = dto.File.Length.ToString(),
                CreatedAt = DateTime.Now,
                Active = true
            };

            _context.UserProfileImages.Add(entity);
            await _context.SaveChangesAsync();


            var profile = await _context.ProfileResponse
            .FromSqlRaw($"SELECT * FROM vw_UserProfile WHERE Id = '{userIdClaim}'")
            .FirstOrDefaultAsync();

            return Ok(new DataResponse
            {
                success = true,
                message = "Succssed",
                data = profile,
                //categories = departments,
            });
        }


 
        [HttpGet("get_doctor")]
        public async Task<IActionResult> GetDoctors(
            [FromQuery] long propertyId)
        {
            //var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            //if (userIdClaim == null)
            //    return Unauthorized();

            var doctors = await _context.DoctorsProfiles
                .Where(x => x.PropertyId == propertyId && x.is_active == true)
                .OrderByDescending(x => x.fullName)
                .Select(x => new {
                    x.Id,
                    x.profileId,
                    x.PropertyId,
                    x.fullName,
                    x.roleNameEn,
                    x.roleNameKh,
                    x.deptNameEn,
                    x.deptNameKh,
                    x.phoneNumber,
                    x.is_active,
                    x.photo,

                }).Take(4)
                .ToListAsync();


            return Ok(doctors);
        }


        [HttpGet("get_doctor_profile")]
        public async Task<IActionResult> GetDoctorProfileDetails([FromQuery] long propertyId, long? ProfileId)
        {
            var profile = await _context.DoctorsProfileDetails
            .FromSqlRaw($"SELECT * FROM vw_doctor_profile_detail WHERE PropertyId = '{propertyId}' AND ProfileId= '{ProfileId}'")
            .FirstOrDefaultAsync();

            var schules = await _context.DoctorSchedules.Where(x => x.ProfileId == ProfileId).ToListAsync();


            return Ok(new ScheduleResponse
            {
                success = true,
                message = "Succssed",
                data = profile,
                schedules = schules,
            });

        }

        

        [HttpGet("get_all_doctor")]
        public async Task<IActionResult> GetAllDoctors(
        [FromQuery] int propertyId,
        [FromQuery] string? keyword,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
        {
            //var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            //if (userIdClaim == null)
            //    return Unauthorized();

            // Base query
            var query = _context.DoctorsProfiles
                .Where(x => x.PropertyId == propertyId && x.is_active == true);

            // 🔍 Search keyword
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();

                query = query.Where(x =>
                    EF.Functions.Like(x.fullName ?? "", $"%{keyword}%") ||
                    EF.Functions.Like(x.roleNameEn ?? "", $"%{keyword}%") ||
                    EF.Functions.Like(x.roleNameKh ?? "", $"%{keyword}%") ||
                    EF.Functions.Like(x.deptNameEn ?? "", $"%{keyword}%") ||
                    EF.Functions.Like(x.deptNameKh ?? "", $"%{keyword}%") ||
                    EF.Functions.Like(x.phoneNumber ?? "", $"%{keyword}%")
                );
            }

            int totalRecords = await query.CountAsync();

            var data = await query
                .OrderBy(x => x.fullName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new
                {
                    x.Id,
                    x.profileId,
                    x.PropertyId,
                    x.fullName,
                    x.roleNameEn,
                    x.roleNameKh,
                    x.deptNameEn,
                    x.deptNameKh,
                    x.phoneNumber,
                    x.is_active,
                    x.photo
                })
                .ToListAsync();

            return Ok(new
            {
                Page = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                Data = data
            });
        }


    }
}

