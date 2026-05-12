using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using HealthCare.Controllers.Models;
using HealthCare.Models;
using HealthCare.Models.auth;
using HealthCare.Models.Context;
using HealthCare.Models.response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using static System.Net.WebRequestMethods;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HealthCare.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _config;
        private readonly ApplicationDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public AuthController(UserManager<User> userManager, IConfiguration config, RoleManager<IdentityRole> roleManager, ApplicationDbContext context, IHttpClientFactory httpClientFactory)
        {
            _userManager = userManager;
            _config = config;
            _roleManager = roleManager;
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync([FromBody] LoginRequest request)
        {
            var user = await _userManager.FindByNameAsync(request.Username);

            if (user == null && !string.IsNullOrEmpty(request.Username))
            {
                user = _userManager.Users
                    .FirstOrDefault(u => u.PhoneNumber == request.Username);
            }

            if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
            {
                return Unauthorized(new ErrorResponse
                {
                    Code = "INVALID_CREDENTIALS",
                    Message = "Username / phone number or password is incorrect.",
                    Error_Code = 1
                });
            }

            if (user.type != "Patient" && user.type != "General")
            {
                return Unauthorized(new ErrorResponse
                {
                    Code = "INVALID_ROLE",
                    Message = "The user is not allowed",
                    Error_Code = 9
                });
            }

            var lastDevice = _context.Devices.Where(x => x.is_active == true && x.UserId == user.Id)
                //.Where(x => x.is_active && x.UserId == user.Id)
                .OrderByDescending(x => x.created_at)
                .FirstOrDefault();

            if (lastDevice == null || lastDevice.device_id != request.device_id)
            {
                _context.Devices.Add(new Devices
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    device_name = request.device_name,
                    device_id = request.device_id,
                    fcm_token = request.fcm_token,
                    plate_form = request.plate_form,
                    is_active = true,
                    created_at = DateTime.UtcNow,
                });
            }

            _context.LoginHistories.Add(new LoginHistory
            {
                UserId = user.Id,
                UserName = user.UserName,
                device_name = request.device_name,
                device_id = request.device_id,
                fcm_token = request.fcm_token,
                plate_form = request.plate_form,
                login_date = DateTime.UtcNow,
            });

            await _context.SaveChangesAsync();

            return Ok(new AuthResponse
            {
                success = true,
                Token = GenerateJwtToken(user),
                Expiration = DateTime.UtcNow.AddYears(1)
            });
        }


        // doctor login
        [HttpPost("doctor_login")]
        public async Task<IActionResult> DoctorLoginAsync([FromBody] LoginRequest request)
        {
            var user = await _userManager.FindByNameAsync(request.Username);

            if (user == null && !string.IsNullOrEmpty(request.Username))
            {
                user = _userManager.Users
                    .FirstOrDefault(u => u.PhoneNumber == request.Username);
            }

            if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
            {
                return Unauthorized(new ErrorResponse
                {
                    Code = "INVALID_CREDENTIALS",
                    Message = "Username / phone number or password is incorrect.",
                    Error_Code = 1
                });
            }

            if (user.type != "Doctor" && user.type != "Nurse")
            {
                return Unauthorized(new ErrorResponse
                {
                    Code = "INVALID_ROLE",
                    Message = "The user is not allowed",
                    Error_Code = 9
                });
            }

            var lastDevice = _context.Devices.Where(x => x.is_active == true && x.UserId == user.Id)
                //.Where(x => x.is_active && x.UserId == user.Id)
                .OrderByDescending(x => x.created_at)
                .FirstOrDefault();

            if (lastDevice == null || lastDevice.device_id != request.device_id)
            {
                _context.Devices.Add(new Devices
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    device_name = request.device_name,
                    device_id = request.device_id,
                    fcm_token = request.fcm_token,
                    plate_form = request.plate_form,
                    is_active = true,
                    created_at = DateTime.UtcNow,
                });
            }

            _context.LoginHistories.Add(new LoginHistory
            {
                UserId = user.Id,
                UserName = user.UserName,
                device_name = request.device_name,
                device_id = request.device_id,
                fcm_token = request.fcm_token,
                plate_form = request.plate_form,
                login_date = DateTime.UtcNow,
            });

            await _context.SaveChangesAsync();

            return Ok(new AuthResponse
            {
                success = true,
                Token = GenerateJwtToken(user),
                Expiration = DateTime.UtcNow.AddYears(1)
            });
        }


        //[HttpPost("login")]
        //public async Task<IActionResult> LoginAsync([FromBody] LoginRequest request)
        //{

        //    var user = await _userManager.FindByNameAsync(request.Username);
        //    if (user != null && await _userManager.CheckPasswordAsync(user, request.Password))
        //    {
        //        if (user.type == "Patient" || user.type == "General")
        //        {
        //            var token = GenerateJwtToken(user);

        //            var check_device = _context.Devices.Where(x => x.is_active == true && x.UserName == request.Username).OrderBy(x => x.created_at).LastOrDefault();

        //            if (request.Username == check_device!.UserName)
        //            {
        //                if (request.device_id != check_device!.device_id)
        //                {

        //                    var device = new Devices
        //                    {
        //                        UserId = user.Id,
        //                        UserName = request.Username,
        //                        device_name = request.device_name,
        //                        device_id = request.device_id,
        //                        fcm_token = request.fcm_token,
        //                        plate_form = request.plate_form,
        //                        is_active = true,
        //                        created_at = DateTime.Now,
        //                    };

        //                    _context.Add(device);
        //                    _context.SaveChanges();
        //                }
        //            }

        //            var loginHistry = new LoginHistory
        //            {
        //                UserId = user.Id,
        //                UserName = request.Username,
        //                device_name = request!.device_name,
        //                device_id = request.device_id,
        //                fcm_token = request!.fcm_token,
        //                plate_form = request!.plate_form,
        //                login_date = DateTime.Now,
        //            };

        //            _context.Add(loginHistry);
        //            _context.SaveChanges();

        //            return Ok(new AuthResponse
        //            {
        //                success = true,
        //                Token = token,
        //                Expiration = DateTime.UtcNow.AddYears(1)
        //            });
        //        }

        //        else
        //        {
        //            return Unauthorized(new ErrorResponse
        //            {
        //                Code = "INVALID_ROLE",
        //                Message = "The username is not allowed",
        //                Error_Code = 9
        //            });


        //        }

        //    }
        //    else if (user != null && await _userManager.CheckPasswordAsync(user, request.phoneNumber))
        //    {
        //        if (user.type == "Patient" || user.type == "General")
        //        {
        //            var token = GenerateJwtToken(user);

        //            var check_device = _context.Devices.Where(x => x.is_active == true && x.PhoneNumber == request.phoneNumber).OrderBy(x => x.created_at).LastOrDefault();

        //            if (request.phoneNumber == check_device!.PhoneNumber)
        //            {
        //                if (request.device_id != check_device!.device_id)
        //                {

        //                    var device = new Devices
        //                    {
        //                        UserId = user.Id,
        //                        UserName = request.Username,
        //                        device_name = request.device_name,
        //                        device_id = request.device_id,
        //                        fcm_token = request.fcm_token,
        //                        plate_form = request.plate_form,
        //                        is_active = true,
        //                        created_at = DateTime.Now,
        //                    };

        //                    _context.Add(device);
        //                    _context.SaveChanges();
        //                }
        //            }

        //            var loginHistry = new LoginHistory
        //            {
        //                UserId = user.Id,
        //                UserName = request.Username,
        //                device_name = request!.device_name,
        //                device_id = request.device_id,
        //                fcm_token = request!.fcm_token,
        //                plate_form = request!.plate_form,
        //                login_date = DateTime.Now,
        //            };

        //            _context.Add(loginHistry);
        //            _context.SaveChanges();

        //            return Ok(new AuthResponse
        //            {
        //                success = true,
        //                Token = token,
        //                Expiration = DateTime.UtcNow.AddYears(1)
        //            });
        //        }

        //        else
        //        {
        //            return Unauthorized(new ErrorResponse
        //            {
        //                Code = "INVALID_ROLE",
        //                Message = "The username is not allowed",
        //                Error_Code = 9
        //            });


        //        }
        //    }
        //    return Unauthorized(new ErrorResponse
        //    {
        //        Code = "INVALID_CREDENTIALS",
        //        Message = "The username or password is incorrect.",
        //        Error_Code = 01
        //    });

        //}


        //[HttpPost("doctor_login")]
        //public async Task<IActionResult> DoctorLoginAsync([FromBody] LoginRequest request)
        //{

        //    var user = await _userManager.FindByNameAsync(request.Username);
        //    if (user != null && await _userManager.CheckPasswordAsync(user, request.Password))
        //    {
        //        if (user.type == "Doctor" || user.type == "Nurse")
        //        {
        //            var token = GenerateJwtToken(user);

        //            var check_device = _context.Devices.Where(x => x.is_active == true && x.UserName == request.Username).OrderBy(x => x.created_at).LastOrDefault();

        //            if (request.Username == check_device!.UserName)
        //            {
        //                if (request.device_id != check_device!.device_id)
        //                {

        //                    var device = new Devices
        //                    {
        //                        UserId = user.Id,
        //                        UserName = request.Username,
        //                        device_name = request.device_name,
        //                        device_id = request.device_id,
        //                        fcm_token = request.fcm_token,
        //                        plate_form = request.plate_form,
        //                        is_active = true,
        //                        created_at = DateTime.Now,
        //                    };

        //                    _context.Add(device);
        //                    _context.SaveChanges();
        //                }
        //            }

        //            var loginHistry = new LoginHistory
        //            {
        //                UserId = user.Id,
        //                UserName = request.Username,
        //                device_name = request!.device_name,
        //                device_id = request.device_id,
        //                fcm_token = request!.fcm_token,
        //                plate_form = request!.plate_form,
        //                login_date = DateTime.Now,
        //            };

        //            _context.Add(loginHistry);
        //            _context.SaveChanges();

        //            return Ok(new AuthResponse
        //            {
        //                success = true,
        //                Token = token,
        //                Expiration = DateTime.UtcNow.AddYears(1)
        //            });
        //        }

        //        else
        //        {
        //            return Unauthorized(new ErrorResponse
        //            {
        //                Code = "INVALID_ROLE",
        //                Message = "The username is not allowed",
        //                Error_Code = 9
        //            });
                

        //        }

        //    }
        //    return Unauthorized(new ErrorResponse
        //    {
        //        Code = "INVALID_CREDENTIALS",
        //        Message = "The username or password is incorrect.",
        //        Error_Code = 01
        //    });

        //}


        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync([FromBody] RegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }


            // 1. Check if phone already exists
            var existingUser = await _userManager.Users
                .FirstOrDefaultAsync(u => u.PhoneNumber == model.PhoneNumber && u.Active == true);

            if (existingUser != null)
            {
                return Unauthorized(new ErrorResponse
                {
                    Code = "PHONE_EXISTS",
                    Message = "Phone number is already registered.",
                    Error_Code = 08
                });
            }

            var user = new User
            {
                UserName = model.UserName,
                //Email = model.Email,
                FullName = model.FirstName + " " + model.LastName,
                Active = true,
                PhoneNumber = model.PhoneNumber,
                type = "Patient",
                device_id = model.device_id,
                device_name = model.device_name,
                fcm_token = model.fcm_token,
                plate_form = model.plate_form,
                //pin_code = model.pin_code,
                created_at = DateTime.Now,
            };

            if (model.Password != model.ConfirmPassword)
            {
                return Unauthorized(new ErrorResponse
                {
                    Code = "PASSWORD_NOT_THE_SAME",
                    Message = "Password and confirmation do not match.",
                    Error_Code = 09

                });
            }


            //var result = "Succeeded";

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                // Generate JWT
                var token = GenerateJwtToken(user);
                //var token = GenerateJwtToken(request.Username);

                // 2. Ensure every role exists
                foreach (var roleName in model.Roles)
                {
                    if (!await _roleManager.RoleExistsAsync(roleName))
                    {
                        var roleResult = await _roleManager.CreateAsync(new IdentityRole(roleName));
                        if (!roleResult.Succeeded)
                            return BadRequest(roleResult.Errors);
                    }

                    var role = await _roleManager.FindByNameAsync(roleName);

                    if (role == null)
                    {
                        return BadRequest("Role not found");
                    }

                    var profiles = new Profiles
                    {
                        UserId = user.Id,
                        identity_number = model.identity_number,
                        Sex = model.Sex,
                        Age = model.Age,
                        dob = model.dob,
                        //email = model.Email,
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        YearOld = model.Age,
                        nssf_nmber = model.nssf_nmber,
                        type = "Patient",
                        phone_number = model.PhoneNumber,
                        //kilo = model.kilo,
                        FullName = model.FirstName + " " + model.LastName,
                        is_active = true,
                        is_deleted = false,
                        created_at = DateTime.Now,
                    };

                    _context.Add(profiles);
                    _context.SaveChanges();


                }

                // 3. Assign roles → inserts into AspNetUserRoles
                var addRolesResult = await _userManager.AddToRolesAsync(user, model.Roles);
                if (!addRolesResult.Succeeded)
                    return BadRequest(addRolesResult.Errors);

                
                var device = new Devices
                {
                    UserId = user.Id,
                    UserName = model.UserName,
                    device_name = model.device_name,
                    device_id = model.device_id,
                    fcm_token = model.fcm_token,
                    plate_form = model.plate_form,
                    PhoneNumber = model.PhoneNumber,
                    is_active = true,
                    created_at = DateTime.Now,
                };

                _context.Add(device);
                _context.SaveChanges();

                var loginHistry = new LoginHistory
                {
                    UserId = user.Id,
                    UserName = model.UserName,
                    device_name = model!.device_name,
                    device_id = model.device_id,
                    fcm_token = model!.fcm_token,
                    plate_form = model!.plate_form,
                    login_date = DateTime.Now,
                };

                _context.Add(loginHistry);
                _context.SaveChanges();

                return Ok(new AuthResponse
                {
                    Token = token,
                    Expiration = DateTime.UtcNow.AddYears(1)
                });

                


            }

            return BadRequest(result.Errors);
        }


        [HttpPost("doctor_register")]
        public async Task<IActionResult> DcotorRegisterAsync([FromBody] DoctorRegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }


            // 1. Check if phone already exists
            var existingUser = await _userManager.Users
                .FirstOrDefaultAsync(u => u.PhoneNumber == model.PhoneNumber && u.Active == true);

            if (existingUser != null)
            {
                return Unauthorized(new ErrorResponse
                {
                    Code = "PHONE_EXISTS",
                    Message = "Phone number is already registered.",
                    Error_Code = 08
                });
            }

            var user = new User
            {
                UserName = model.UserName,
                //Email = model.Email,
                FullName = model.FirstName + " " + model.LastName,
                Active = true,
                PhoneNumber = model.PhoneNumber,
                type = model.type,
                device_id = model.device_id,
                device_name = model.device_name,
                fcm_token = model.fcm_token,
                plate_form = model.plate_form,
                //pin_code = model.pin_code,
                created_at = DateTime.Now,
            };

            if (model.Password != model.ConfirmPassword)
            {
                return Unauthorized(new ErrorResponse
                {
                    Code = "PASSWORD_NOT_THE_SAME",
                    Message = "Password and confirmation do not match.",
                    Error_Code = 09

                });
            }


            //var result = "Succeeded";

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                // Generate JWT
                var token = GenerateJwtToken(user);
                //var token = GenerateJwtToken(request.Username);

                // 2. Ensure every role exists
                foreach (var roleName in model.Roles)
                {
                    if (!await _roleManager.RoleExistsAsync(roleName))
                    {
                        var roleResult = await _roleManager.CreateAsync(new IdentityRole(roleName));
                        if (!roleResult.Succeeded)
                            return BadRequest(roleResult.Errors);
                    }

                    var role = await _roleManager.FindByNameAsync(roleName);

                    if (role == null)
                    {
                        return BadRequest("Role not found");
                    }

                    var profiles = new Profiles
                    {
                        UserId = user.Id,
                        identity_number = model.identity_number,
                        Sex = model.Sex,
                        Age = model.Age,
                        dob = model.dob,
                        //email = model.Email,
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        YearOld = model.Age,
                        nssf_nmber = model.nssf_nmber,
                        type = model.type,
                        phone_number = model.PhoneNumber,
                        //kilo = model.kilo,
                        FullName = model.FirstName + " " + model.LastName,
                        is_active = true,
                        is_deleted = false,
                        created_at = DateTime.Now,
                    };

                    _context.Add(profiles);
                    _context.SaveChanges();

                    var doctors = new Doctors
                    {
                        profileId = profiles.Id.ToString(),
                        userId = user.Id,
                        propertyId = model.PropertyId,
                        RoleId = role.Id,
                        CreatedAt = DateTime.Now,
                        Active = true

                    };

                    _context.Add(doctors);
                    _context.SaveChanges();

                }

                // 3. Assign roles → inserts into AspNetUserRoles
                var addRolesResult = await _userManager.AddToRolesAsync(user, model.Roles);
                if (!addRolesResult.Succeeded)
                    return BadRequest(addRolesResult.Errors);









                var device = new Devices
                {
                    UserId = user.Id,
                    UserName = model.UserName,
                    device_name = model.device_name,
                    device_id = model.device_id,
                    fcm_token = model.fcm_token,
                    plate_form = model.plate_form,
                    PhoneNumber = model.PhoneNumber,
                    is_active = true,
                    created_at = DateTime.Now,
                };

                _context.Add(device);
                _context.SaveChanges();

                var loginHistry = new LoginHistory
                {
                    UserId = user.Id,
                    UserName = model.UserName,
                    device_name = model!.device_name,
                    device_id = model.device_id,
                    fcm_token = model!.fcm_token,
                    plate_form = model!.plate_form,
                    login_date = DateTime.Now,
                };

                _context.Add(loginHistry);
                _context.SaveChanges();

                return Ok(new AuthResponse
                {
                    Token = token,
                    Expiration = DateTime.UtcNow.AddYears(1)
                });




            }

            return BadRequest(result.Errors);
        }



        private string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(ClaimTypes.Role, "Admin"),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"]!)
            );
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddYears(1),
                //expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [HttpPost("verified-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtp request)
        {
            string project_id = "6CFCB401-76AC-4864-9186-C661EBCEB563";
            string token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJleHAiOjU0ODYxNjA4MzUsImlzcyI6Ik1DU0lzc3VlciIsImF1ZCI6Ik1DU0lzc3VlciJ9.Qyi2OYHSwDgqUcXv08DLapfrQZJjtZGVnnKuHObuBIc";
            var client = _httpClientFactory.CreateClient();
            string contry_code = "855";

            // external API endpoint
            var url = "https://notifiapi.mcs.gov.kh/api/v1/otp/verify_otp_number";

            // set headers
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
            client.DefaultRequestHeaders.Add("Accept", "application/json");

            // convert request body to JSON
            var jsonBody = JsonSerializer.Serialize(new
            {
                otp_number = request.otp_number,
                mobile_phone = contry_code + request.mobile_phone,
                project_id = project_id

            });

            var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            // call POST
            var response = await client.PostAsync(url, content);

            // check response
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return StatusCode((int)response.StatusCode, new { message = "OTP request failed", error });
            }

            var result = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            OtpVerifyResponse? verifyResponse = null;
            try
            {
                verifyResponse = JsonSerializer.Deserialize<OtpVerifyResponse>(result, options);
            }
            catch
            {
                return BadRequest(new { success = false, message = "Invalid JSON response", raw = result });
            }

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode, new
                {
                    success = false,
                    //message = verifyResponse?.Message ?? "Verification failed",
                    response = verifyResponse
                });
            }

            if (verifyResponse != null && verifyResponse.Success == false)
            {
                return BadRequest(new
                {
                    success = false,
                   
                    //message = verifyResponse.Message ?? "Invalid OTP",
                    response = verifyResponse
                });
            }



            if (verifyResponse != null && verifyResponse.Success == true) { 

                var verified = new PhoneVerified
                {
                    PhoneNumber = contry_code + request.mobile_phone,
                    OTP = request.otp_number,
                    Verified = true,
                    Date = DateTime.Now
                };


                if (verifyResponse.Message != "Otp Number is expired.") {
                    _context.PhoneVerifieds.Add(verified);
                    await _context.SaveChangesAsync();
                }

          

                return Ok(new
                {
                    success = true,
                    //message = verifyResponse?.Message ?? "OTP verified successfully",
                    response = verifyResponse
                    
                });

            }



            return BadRequest(new
            {
                success = false,
                //message = verifyResponse.Message ?? "Invalid OTP",
                response = verifyResponse
            });

            //return Ok(JsonSerializer.Deserialize<object>(result));
        }


        [HttpPost("send-otp")]
        public async Task<IActionResult> SendOtp([FromBody] SendOtp request)
        {
            string project_id = "6CFCB401-76AC-4864-9186-C661EBCEB563";
            string token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJleHAiOjU0ODYxNjA4MzUsImlzcyI6Ik1DU0lzc3VlciIsImF1ZCI6Ik1DU0lzc3VlciJ9.Qyi2OYHSwDgqUcXv08DLapfrQZJjtZGVnnKuHObuBIc";
            var client = _httpClientFactory.CreateClient();
            string contry_code = "855";

            var existing = _context.Users.Where(x => x.Active == true && x.PhoneNumber == request.recipient).FirstOrDefault();

            SendOtpReponse? sendOtpReponse = null;

            if (existing != null) {

                return Ok(new
                {
                    success = false,
                    message = "Existing",
                    //response = sendOtpReponse
                });

            }


            // external API endpoint
            var url = "https://notifiapi.mcs.gov.kh/api/v1/otp/get_otp_number?project_id=" + project_id;

            // set headers
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
            client.DefaultRequestHeaders.Add("Accept", "application/json");

            // convert request body to JSON
            var jsonBody = JsonSerializer.Serialize(new
            {
                body = request.body,
                recipient = contry_code + request.recipient,
                label = request.label

            });

            var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            // call POST
            var response = await client.PostAsync(url, content);
            var result = await response.Content.ReadAsStringAsync();


            //SendOtpReponse? sendOtpReponse = null;
            try
            {
                sendOtpReponse = JsonSerializer.Deserialize<SendOtpReponse>(result, options);
            }
            catch
            {
                return BadRequest(new { success = false, message = "Invalid JSON response", raw = result });
            }

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode, new
                {
                    success = false,
                    //message = sendOtpReponse?.Message ?? "Send failed",
                    response = sendOtpReponse
                });
            }

            if (sendOtpReponse != null && sendOtpReponse.Success == false)
            {
                return BadRequest(new
                {
                    success = false,
                    //message = sendOtpReponse.Message ?? "Invalid",
                    response = sendOtpReponse
                });
            }

            return Ok(new
            {
                success = true,
                //message = sendOtpReponse?.Message ?? "OTP sent successfully",
                response = sendOtpReponse
            });


            // check response
            //if (!response.IsSuccessStatusCode)
            //{
            //    var error = await response.Content.ReadAsStringAsync();
            //    return StatusCode((int)response.StatusCode, new { message = "OTP request failed", error });
            //}

            //var result = await response.Content.ReadAsStringAsync();
            //return Ok(JsonSerializer.Deserialize<object>(result));
        }


        [HttpPost("request_reset")]
        public async Task<IActionResult> RequestResetPassword([FromBody] ResetModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }


            // 1. Check if phone already exists
            var existingUser = await _context.Profiles
                .FirstOrDefaultAsync(u => u.phone_number == model.PhoneNumber && u.is_active == true && u.identity_number == model.identity_number);

            if (existingUser == null)
            {
                return Unauthorized(new ErrorResponse
                {
                    Code = "USER_NOT_FOUND",
                    Message = "User not found",
                    Error_Code = 90
                });
            }

            string project_id = "6CFCB401-76AC-4864-9186-C661EBCEB563";
            string token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJleHAiOjU0ODYxNjA4MzUsImlzcyI6Ik1DU0lzc3VlciIsImF1ZCI6Ik1DU0lzc3VlciJ9.Qyi2OYHSwDgqUcXv08DLapfrQZJjtZGVnnKuHObuBIc";
            var client = _httpClientFactory.CreateClient();
            string contry_code = "855";

            // external API endpoint
            var url = "https://notifiapi.mcs.gov.kh/api/v1/otp/get_otp_number?project_id=" + project_id;

            // set headers
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
            client.DefaultRequestHeaders.Add("Accept", "application/json");

            // convert request body to JSON
            var jsonBody = JsonSerializer.Serialize(new
            {
                body = "is your authentication code.Don't share it with anyone.",
                recipient = contry_code + model.PhoneNumber,
                label = "nomsa-mcs"

            });

            var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            // call POST
            var response = await client.PostAsync(url, content);
            var result = await response.Content.ReadAsStringAsync();


            SendOtpReponse? sendOtpReponse = null;
            try
            {
                sendOtpReponse = JsonSerializer.Deserialize<SendOtpReponse>(result, options);
            }
            catch
            {
                return BadRequest(new { success = false, message = "Invalid JSON response", raw = result });
            }

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode, new
                {
                    success = false,
                    //message = sendOtpReponse?.Message ?? "Send failed",
                    response = sendOtpReponse
                });
            }

            if (sendOtpReponse != null && sendOtpReponse.Success == false)
            {
                return BadRequest(new
                {
                    success = false,
                    //message = sendOtpReponse.Message ?? "Invalid",
                    response = sendOtpReponse
                });
            }

            return Ok(new
            {
                success = true,
                //message = sendOtpReponse?.Message ?? "OTP sent successfully",
                response = sendOtpReponse
            });



        }

        [HttpPost("force-reset-password")]
        public async Task<IActionResult> ForceResetPassword(
        [FromBody] ResetPasswordRequest model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = _userManager.Users.FirstOrDefault(u => u.PhoneNumber == model.PhoneNumber && u.Active == true);

            if (user == null)
                return BadRequest(new { success = false, message = "User not found", raw = user });

            await _userManager.RemovePasswordAsync(user);

            var result = await _userManager.AddPasswordAsync(
                user,
                model.NewPassword
            );

            if (!result.Succeeded)
                return BadRequest(result.Errors);

    
            await _userManager.UpdateAsync(user);

            return Ok(new { message = "Password reset successful", code = 300, status = true });

        }



        [Authorize]
        [HttpPost("edit-username")]
        public async Task<IActionResult> UpdateUsernameAsync(ResetUserName model)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized();

            var user = await _userManager.FindByIdAsync(userIdClaim);

            if (user == null)
                return Ok(new { message = "User not found", status = false });

            var user_exsiting = await _userManager.FindByNameAsync(model.newUsername);

            if (user_exsiting != null)
            {
                return Ok(new { message = "Username is already exisist", status = true, code = 551 });
            }
            

            user.UserName = model.newUsername;
            user.NormalizedUserName = model.newUsername!.ToUpper();


            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new Exception(errors);
            }

            return Ok(new { message = "Review edit successfully", status = true, code = 550 });
           
         
        }



    }
}

