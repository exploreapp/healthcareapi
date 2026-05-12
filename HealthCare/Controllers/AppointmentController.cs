using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using FirebaseAdmin.Messaging;
using HealthCare.Models;
using HealthCare.Models.auth;
using HealthCare.Models.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HealthCare.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentController : ControllerBase
    {

        private readonly UserManager<User> _userManager;
        private readonly IConfiguration _config;
        private readonly ApplicationDbContext _context;


        public AppointmentController(UserManager<User> userManager, IConfiguration config, ApplicationDbContext context)
        {
            _userManager = userManager;
            _config = config;
            _context = context;
            //_env = env;
        }

        [Authorize]
        [HttpPost("add")]
        public async Task<IActionResult> AddAppointment([FromBody] CreateAppointmentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized();


            if (dto.BookForAnother == true)
            {
             
                // Create appointment entity
                var appointment = new Appointment
                {
                    PropertyId = dto.PropertyId,
                    AppointmentDate = dto.AppointmentDate,
                    AppointmentTime = TimeSpan.Parse(dto.AppointmentTime!),
                    BookedByUserId = userIdClaim!,
                    Notes = dto.Note,
                    Status = "P",
                    CreatedAt = DateTime.Now,
                    Active = true,
                };

                _context.Appointments.Add(appointment);
                await _context.SaveChangesAsync();


                // Create appointment entity
                var patient = new Patient
                {
                    AppointmentId = appointment.AppointmentId,
                    FullName = dto.FullName,
                    Gender = dto.Gender,
                    YearOld = dto.YearOld,
                    NSSF = dto.NSSF,
                    Related = dto.Related,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                _context.Patients.Add(patient);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    appointmentId = appointment.AppointmentId,
                    message = "Appointment created successfully."
                });
            }
            else {
               
                // Create appointment entity
                var appointment = new Appointment
                {
                    PropertyId = dto.PropertyId,
                    AppointmentDate = dto.AppointmentDate,
                    AppointmentTime = TimeSpan.Parse(dto.AppointmentTime!),
                    BookedByUserId = userIdClaim!,
                    Notes = dto.Note,
                    Status = "P",
                    CreatedAt = DateTime.Now,
                    Active = true,
                };

                _context.Appointments.Add(appointment);
                await _context.SaveChangesAsync();


                return Ok(new
                {
                    success = true,
                    appointmentId = appointment.AppointmentId,
                    message = "Appointment created successfully."
                });
            }


        }

        [Authorize]
        [HttpGet("getAppointment")]
        public async Task<IActionResult> GetAppointmentByProperty(
          [FromQuery] int page = 1,
          [FromQuery] int pageSize = 20,
          [FromQuery] string sort = "latest",
          [FromQuery] string status = "P",
          [FromQuery] string? filterMonth = null
       )
        {

            // 1️⃣ Get user ID from token
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized();

            var propertyId = await _context.Doctors
                .Where(x => x.userId == userIdClaim && x.Active == true)
                .Select(p => p.propertyId)
                .FirstOrDefaultAsync();


            var query = _context.AppointmentDtos.Where(p => p.PropertyId.ToString() == propertyId.ToString()).Select(r => new
            {
                r.AppointmentId,
                r.AppointmentTime,
                r.AppointmentDate,
                r.Status,
                r.PatientName,
                r.Gender,
                r.NSSF,
                r.photo,
                r.AccountName,
                r.PropertyId,
                r.PropertyAddress,
                r.CreatedAt,
                r.PropertyNameEn,
                r.PropertyNameKh,
                r.DoctorName,
                r.SpecialistsEn,
                r.SpecialistsKh,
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
            query = query.Where(r => r.CreatedAt >= monthStart && r.CreatedAt <= monthEnd && r.Status == status);


            // Apply sorting
            query = sort.ToLower() switch
            {
                "oldest" => query.OrderBy(r => r.CreatedAt),
                "highest" => query.OrderByDescending(r => r.CreatedAt),
                "lowest" => query.OrderBy(r => r.CreatedAt),
                _ => query.OrderByDescending(r => r.CreatedAt),
            };

            int totalRecords = await query.CountAsync();

            var data = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new AppointmentDtoView
            {
                AppointmentId = x.AppointmentId,
                AppointmentDate = x.AppointmentDate ?? "",
                AppointmentTime = x.AppointmentTime ?? "",
                Status = x.Status ?? "",
                PatientName = x.PatientName ?? "",
                Gender = x.Gender ?? "",
                NSSF = x.NSSF ?? "",
                photo = x.photo ?? "",
                AccountName = x.AccountName ?? "",
                PropertyNameEn = x.PropertyNameEn ?? "",
                PropertyNameKh = x.PropertyNameKh ?? "",
                PropertyId = x.PropertyId ?? 0,
                PropertyAddress = x.PropertyAddress ?? "",
                CreatedAt = x.CreatedAt,
                DoctorName = x.DoctorName ?? "",
                SpecialistsEn = x.SpecialistsEn ?? "",
                SpecialistsKh = x.SpecialistsKh ?? "",
            })
            .Where(x => x.Status == status).ToListAsync();

            //return Ok(data);
            return Ok(new PagedResult1<AppointmentDtoView>
            {
                Page = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                Data = data
            });





        }


        [Authorize]
        [HttpGet("get")]
        public async Task<IActionResult> GetAppointments(
           [FromQuery] int page = 1,
           [FromQuery] int pageSize = 20,
           [FromQuery] string sort = "latest",
           [FromQuery] string? filterMonth = null
        )
        {

            // 1️⃣ Get user ID from token
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized();

            var query = _context.AppointmentDtos.Where(p => p.BookedByUserId == userIdClaim).Select(r => new 
            {
                r.AppointmentId,
                r.AppointmentTime,
                r.AppointmentDate,
                r.Status,
                r.PatientName,
                r.Gender,
                r.NSSF,
                r.photo,
                r.PropertyNameEn,
                r.PropertyNameKh,
                r.PropertyId,
                r.PropertyAddress,
                r.CreatedAt,
                r.DoctorName,
                r.SpecialistsEn,
                r.SpecialistsKh,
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
            query = query.Where(r => r.CreatedAt >= monthStart && r.CreatedAt <= monthEnd);


            // Apply sorting
            query = sort.ToLower() switch
            {
                "oldest" => query.OrderBy(r => r.CreatedAt),
                "highest" => query.OrderByDescending(r => r.CreatedAt),
                "lowest" => query.OrderBy(r => r.CreatedAt),
                _ => query.OrderByDescending(r => r.CreatedAt),
            };

            int totalRecords = await query.CountAsync();

            var data = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new AppointmentDtoView
            {
                AppointmentId = x.AppointmentId,
                AppointmentDate = x.AppointmentDate ?? "",
                AppointmentTime = x.AppointmentTime ?? "",
                Status = x.Status ?? "",
                PatientName = x.PatientName ?? "",
                Gender = x.Gender ?? "",
                NSSF = x.NSSF ?? "",
                photo = x.photo ?? "",
                PropertyNameKh = x.PropertyNameKh ?? "",
                PropertyNameEn = x.PropertyNameEn ?? "",
                PropertyId = x.PropertyId ?? 0,
                PropertyAddress = x.PropertyAddress ?? "",
                CreatedAt = x.CreatedAt,
                DoctorName = x.DoctorName ?? "",
                SpecialistsEn = x.SpecialistsEn ?? "",
                SpecialistsKh = x.SpecialistsKh ?? "",
            })
            .ToListAsync();



            //return Ok(data);
            return Ok(new PagedResult1<AppointmentDtoView>
            {
                Page = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                Data = data
            });





        }


        [Authorize]
        [HttpGet("getAppointmentUp")]
        public async Task<IActionResult> GetAppointmentsByUp(
          [FromQuery] int page = 1,
          [FromQuery] int pageSize = 20,
          [FromQuery] string sort = "latest"
        )
        {

            // 1️⃣ Get user ID from token
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized();

            var now = DateTime.Now;
            var today = now.Date;
            var currentTime = now.TimeOfDay;

            var query = _context.AppointmentDtoUps.Where(p => p.BookedByUserId == userIdClaim).Select(r => new
            {
                r.AppointmentId,
                r.AppointmentTime,
                r.AppointmentDate,
                r.Status,
                r.PatientName,
                r.Gender,
                r.NSSF,
                r.photo,
                r.PropertyNameKh,
                r.PropertyNameEn,
                r.PropertyId,
                r.PropertyAddress,
                r.CreatedAt,
                r.DoctorName,
                r.SpecialistsEn,
                r.SpecialistsKh,
                r.DoctorPhone,

            });


            // Apply sorting
            query = sort.ToLower() switch
            {
                "oldest" => query.OrderBy(r => r.CreatedAt),
                "highest" => query.OrderByDescending(r => r.CreatedAt),
                "lowest" => query.OrderBy(r => r.CreatedAt),
                _ => query.OrderByDescending(r => r.CreatedAt),
            };

            //query.Where(s => s.CreatedAt!.Value.Date + s.AppointTime > now)
            //.OrderBy(s => s.CreatedAt)
            //.ThenBy(s => s.AppointTime);
         

            int totalRecords = await query.CountAsync();

            var data = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new AppointmentDtoViewUp
            {
                AppointmentId = x.AppointmentId,
                AppointmentDate = x.AppointmentDate ?? "",
                AppointmentTime = x.AppointmentTime ?? "",
                Status = x.Status ?? "",
                PatientName = x.PatientName ?? "",
                Gender = x.Gender ?? "",
                NSSF = x.NSSF ?? "",
                photo = x.photo ?? "",
                PropertyNameKh = x.PropertyNameKh ?? "",
                PropertyNameEn = x.PropertyNameEn ?? "",
                PropertyId = x.PropertyId ?? 0,
                PropertyAddress = x.PropertyAddress ?? "",
                CreatedAt = x.CreatedAt,
                DoctorName = x.DoctorName ?? "",
                SpecialistsEn = x.SpecialistsEn ?? "",
                SpecialistsKh = x.SpecialistsKh ?? "",
                DoctorPhone = x.DoctorPhone ?? "",
                
            })
            .OrderBy(x => x.AppointmentDate).ToListAsync();



            //return Ok(data);
            return Ok(new PagedResult1<AppointmentDtoViewUp>
            {
                Page = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                Data = data
            });





        }


        [Authorize]
        [HttpPost("cancel/{id}")]
        public async Task<IActionResult> CancelAppointment(int? id)
        {
            var appointment = await _context.Appointments.FindAsync(id);

            if (appointment == null)
                return NotFound();

            appointment.Status = "C";
            appointment.Active = false;
            appointment.UpdatedAt = DateTime.Now;
            _context.Appointments.Update(appointment);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Appointment cancelled",
                code = 206,
            });
        }

        [Authorize]
        [HttpPost("updated_status")]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateStatus model)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var appointment = await _context.Appointments.FindAsync(model.id);

            if (appointment == null)
                return NotFound();

            appointment.Status = model.status;
            appointment.UpdatedAt = DateTime.Now;
            appointment.StatusBy = userIdClaim;
            _context.Appointments.Update(appointment);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Status Updated",
                code = 205
            });
        }


      

    }
}

