using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core.Tokenizer;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using FirebaseAdmin.Messaging;
using HealthCare.Models;
using HealthCare.Models.auth;
using HealthCare.Models.Context;
using HealthCare.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using static Google.Apis.Requests.BatchRequest;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HealthCare.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly IConfiguration _config;
        private readonly ApplicationDbContext _context;
        private readonly string _projectId;
        private readonly HttpClient _httpClient = new HttpClient();
        
        //private readonly string serviceAccount = Path.Combine(AppContext.BaseDirectory, "healthcare-d1ae0-firebase-adminsdk-fbsvc-ffd09bb334.json");

        public NotificationController(UserManager<User> userManager, IConfiguration config, ApplicationDbContext context)
        {
            _userManager = userManager;
            _config = config;
            _context = context;
            //_tokenProvider = new FirebaseTokenProvider(serviceAccount);
            _projectId = "healthcare-d1ae0";
            //_env = env;
        }

        public class PushRequest
        {
            public List<string> tokens { get; set; } = new();
            public string title { get; set; } = string.Empty;
            public string body { get; set; } = string.Empty;
        }


        public class PushRequest1
        {
            public string deviceToken { get; set; } = string.Empty;
            public string title { get; set; } = string.Empty;
            public string body { get; set; } = string.Empty;
        }

        //[HttpPost("noti")]
        //public async Task SendNotificationAsync([FromBody] PushRequest1 request)
        //{
        //    var message = new Message()
        //    {
        //        Token = request.deviceToken,
        //        Notification = new Notification()
        //        {
        //            Title = request.title,
        //            Body = request.body
        //        }
        //    };

        //    //try
        //    //{
        //        string response = await FirebaseMessaging.DefaultInstance.SendAsync(message);
        //        Console.WriteLine($"Successfully sent message: {response}");
        //    //}
        //    //catch (FirebaseMessagingException ex)
        //    //{
        //    //    // Handle the 404 / Unregistered error
        //    //    if (ex.MessagingErrorCode == MessagingErrorCode.Unregistered)
        //    //    {
        //    //        Console.WriteLine("Error: Token is no longer valid (404).");
        //    //        await RemoveTokenFromDatabase(request.deviceToken);
        //    //    }
        //    //    else
        //    //    {
        //    //        Console.WriteLine($"Firebase Error: {ex.MessagingErrorCode} - {ex.Message}");
        //    //    }
        //    //}
        //    //catch (Exception ex)
        //    //{
        //    //    Console.WriteLine($"General Error: {ex.Message}");
        //    //}
        //}

        //private async Task RemoveTokenFromDatabase(string token)
        //{
        //    // TODO: Add your logic here to delete the token from your SQL/NoSQL DB
        //    Console.WriteLine($"Cleanup: Removing token {token} from database...");
        //    await Task.CompletedTask;
        //}

        //[HttpPost("noti")]
        //public async Task<IActionResult> SendMulticastAsync([FromBody] PushRequest request)
        //{
        //    if (request.tokens == null || request.tokens.Count == 0)
        //        return BadRequest("FCM tokens are required.");

        //    var message = new MulticastMessage()
        //    {
        //        Tokens = request.tokens,
        //        Notification = new Notification
        //        {
        //            Title = request.title,
        //            Body = request.body
        //        }
        //    };

        //    // Send push notification
        //    var response = await FirebaseMessaging
        //        .DefaultInstance
        //        .SendMulticastAsync(message);

        //    return Ok(new
        //    {
        //        successCount = response.SuccessCount,
        //        failureCount = response.FailureCount,
        //        responses = response.Responses.Select((r, i) => new
        //        {
        //            token = request.tokens[i],
        //            success = r.IsSuccess,
        //            error = r.Exception?.Message
        //        })
        //    });
        //}



        //public class PushRequest
        //{
        //    public string? messageId { get; set; }
        //    public string? accessToken { get; set; }
        //    public string? tokens { get; set; }
        //    public string? title { get; set; }
        //    public string? body { get; set; }
        //}


        //[HttpPost("noti")]
        //private async Task<IActionResult> SendMulticastAsync([FromBody] PushRequest1 request1)
        //{
        //    if (string.IsNullOrEmpty(request1.deviceToken))
        //        throw new ArgumentNullException(nameof(request1.deviceToken));

        //    if (request1.tokens!.Count() == 0)
        //        throw new ArgumentNullException(nameof(request1.tokens));

        //    request1.messageId = $"admin_{DateTime.UtcNow:yyyyMMddHHmmss}";

        //    var results = new List<object>();
        //    int sentCount = 0;




        //    var message = new
        //    {
        //        message = new
        //        {
        //            token = request1.tokens,
        //            notification = new
        //            {
        //                title = request1.title,
        //                body = request1.body
        //            }
        //        }
        //    };

        //    var request = new HttpRequestMessage(HttpMethod.Post,
        //        $"https://fcm.googleapis.com/v1/projects/{_projectId}/messages:send");

        //    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", request1.accessToken);
        //    request.Content = new StringContent(JsonConvert.SerializeObject(message), Encoding.UTF8, "application/json");

        //    var response = await _httpClient.SendAsync(request);
        //    var responseBody = await response.Content.ReadAsStringAsync();

        //    if (response.IsSuccessStatusCode)
        //    {
        //        //NotificationTracker.MarkAsSent(messageId, tokens);
        //        //sentCount++;
        //    }

        //    results.Add(new
        //    {
        //        request1.tokens,
        //        status = response.StatusCode,
        //        response = responseBody,
        //        sent = sentCount
        //    });

        //    //var entity = new tbl_article
        //    //{
        //    //    title = title,
        //    //    content = body,
        //    //    created_at = DateTime.Now,
        //    //    read = false,
        //    //    type = 2,
        //    //    is_active = false,
        //    //    message_id = messageId,
        //    //    province_id = province_id.HasValue ? province_id : 0,
        //    //    org_type_id = org_type_id.HasValue ? org_type_id : 0,
        //    //    ministry_id = ministry_id.HasValue ? ministry_id : 0,
        //    //    gendept_id = gendept_id.HasValue ? gendept_id : 0,
        //    //    dept_id = dept_id.HasValue ? dept_id : 0,
        //    //    author = author,
        //    //    user_account = user_name,
        //    //    from = "Admin",
        //    //    from_user = "Admin",

        //    //};

        //    //_context.tbl_article.Add(entity);
        //    //await _context.SaveChangesAsync();

        //    var resultContent = new StringContent(JsonConvert.SerializeObject(results), Encoding.UTF8, "application/json");
        //    return Ok(resultContent);
        //    //return new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = resultContent };
        //}


        //[HttpPost("send-notification")]
        //public async Task<IActionResult> SendNotification([FromBody] CreateNotificationDto dto)
        //{
        //    var tokens = await _context.Devices
        //        .Where(d => d.UserId == dto.UserId && d.is_active == true)
        //        .Select(d => d.fcm_token)
        //        .ToListAsync();

        //    if (!tokens.Any())
        //        return NotFound("No active device tokens found.");

        //    foreach (var token in tokens)
        //    {
        //        var message = new Message()
        //        {
        //            Token = token,
        //            Notification = new Notification
        //            {
        //                Title = dto.Title,
        //                Body = dto.Body
        //            }
        //        };


        //        await FirebaseMessaging.DefaultInstance.SendAsync(message);
        //        //var message = new Message
        //        //{
        //        //    Token = token,
        //        //    Notification = new Notification
        //        //    {
        //        //        Title = dto.Title,
        //        //        Body = dto.Body
        //        //    }
        //        //};

        //        //await FirebaseMessaging.DefaultInstance.SendAsync(message);


        //    }

        //    var entity = new Notifications
        //    {
        //        UserId = dto.UserId,
        //        Title = dto.Title,
        //        Body = dto.Body,
        //        Type = dto.Type,
        //        IsRead = false,
        //        CreatedAt = DateTime.UtcNow,
        //        NotificationTime = DateTime.UtcNow.TimeOfDay,
        //    };

        //    _context.Notifications.Add(entity);
        //    await _context.SaveChangesAsync();

        //    return Ok("Notifications sent.");
        //}


        //[HttpPost("send-notification")]
        //public async Task<IActionResult> SendNotification([FromBody] CreateNotificationDto dto)
        //{
        //    var tokens = await _context.Devices
        //        .Where(d => d.UserId == dto.UserId && d.is_active == true)
        //        .Select(d => d.fcm_token)
        //        .ToListAsync();

        //    if (tokens.Count == 0)
        //        return NotFound("No active device tokens.");

        //    var multicastMessage = new MulticastMessage
        //    {
        //        Tokens = tokens,
        //        Notification = new Notification
        //        {
        //            Title = dto.Title,
        //            Body = dto.Body
        //        }
        //    };

        //    try
        //    {
        //        var response = await FirebaseMessaging.DefaultInstance.SendAsync(multicastMessage);

        //        // save notification in DB (optional)
        //        _context.Notifications.Add(new Notifications
        //        {
        //            UserId = dto.UserId,
        //            Title = dto.Title,
        //            Body = dto.Body,
        //            Type = dto.Type,
        //            IsRead = false,
        //            CreatedAt = DateTime.UtcNow,
        //            NotificationTime = DateTime.UtcNow.TimeOfDay
        //        });
        //        await _context.SaveChangesAsync();

        //        // deactivate invalid tokens
        //        for (int i = 0; i < response.Responses.Count; i++)
        //        {
        //            if (!response.Responses[i].IsSuccess)
        //            {
        //                var token = tokens[i];
        //                var device = await _context.Devices.FirstOrDefaultAsync(d => d.fcm_token == token);
        //                if (device != null)
        //                {
        //                    device.is_active = false;
        //                    _context.Devices.Update(device);
        //                }
        //            }
        //        }
        //        await _context.SaveChangesAsync();

        //        return Ok(new { success = response.SuccessCount, failure = response.FailureCount });
        //    }
        //    catch (FirebaseMessagingException ex)
        //    {
        //        return StatusCode(500, new
        //        {
        //            ex.Message,
        //            ErrorCode = ex.MessagingErrorCode?.ToString()
        //        });
        //    }
        //}


        [HttpPost("send-notification")]
        public async Task<IActionResult> SendTest([FromBody] CreateNotificationDto dto)
        {
            
            var tokens = await _context.Devices
                .Where(d => d.UserId == dto.UserId && d.is_active == true)
                .Select(d => d.fcm_token)
                .ToListAsync();

            if (!tokens.Any())
                return NotFound("No active device tokens found.");

            foreach (var token in tokens)
            {
                var message = new Message()
                {
                    Token = token,
                    Notification = new Notification
                    {
                        Title = dto.Title,
                        Body = dto.Body
                    }
                };

                await FirebaseMessaging.DefaultInstance.SendAsync(message);
            }

            

            try
            {
                

                var entity = new Notifications
                {
                    UserId = dto.UserId,
                    Title = dto.Title,
                    Body = dto.Body,
                    Type = dto.Type,
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow,
                    NotificationTime = DateTime.UtcNow.TimeOfDay,
                };

                _context.Notifications.Add(entity);
                await _context.SaveChangesAsync();


                //await _badgeService.SendBadgeUpdate(dto.UserId);

                return Ok(new { success = true });
            }
            catch (FirebaseMessagingException ex)
            {
                return StatusCode(500, new
                {
                    ex.Message,
                    ErrorCode = ex.MessagingErrorCode?.ToString(),
                    Inner = ex.InnerException?.Message
                });
            }



        }


        //[HttpPost("noti")]
        //public async Task<IActionResult> SendPush([FromBody] PushRequest1 request)
        //{
        //    var message = new Message
        //    {
        //        Token = request.deviceToken,
        //        Notification = new Notification
        //        {
        //            Title = "Hello 👋",
        //            Body = "Push from .NET Core on Mac"
        //        },
        //        Data = new Dictionary<string, string>
        //    {
        //        { "type", "test" }
        //    }
        //    };

        //    string result = await FirebaseMessaging.DefaultInstance.SendAsync(message);
        //    return Ok(new { messageId = result });
        //}


        //[HttpPost("noti")]
        //public async Task SendPushAsync(string fcmToken)
        //{
        //    var message = new Message
        //    {
        //        Token = fcmToken,
        //        Notification = new Notification
        //        {
        //            Title = "Hello 👋",
        //            Body = "Push from .NET Core"
        //        },
        //        Data = new Dictionary<string, string>
        //{
        //    { "type", "test" }
        //}
        //    };

        //    string response = await FirebaseMessaging.DefaultInstance.SendAsync(message);
        //    Console.WriteLine("Sent message: " + response);
        //}

        //[HttpPost("send")]
        //public async Task<string> SendNotificationAsync(string deviceToken, string title, string body)
        //{
        //    var message = new Message()
        //    {
        //        Token = deviceToken,
        //        Notification = new Notification()
        //        {
        //            Title = title,
        //            Body = body
        //        },
        //        // Optional: Custom data sent to the app
        //        Data = new Dictionary<string, string>()
        //{
        //    { "click_action", "FLUTTER_NOTIFICATION_CLICK" },
        //    { "id", "1" }
        //}
        //    };

        //    // Send the message and get the response
        //    string response = await FirebaseMessaging.DefaultInstance.SendAsync(message);
        //    return response; // Returns a message ID string
        //}

        //[HttpPost("send")]
        //public async Task<IActionResult> Send([FromBody] CreateNotificationDto dto)
        //{
        //    if (string.IsNullOrEmpty(dto.FcmToken))
        //        return BadRequest("FCM token is required.");

        //    var message = new Message
        //    {
        //        Token = dto.FcmToken,
        //        Notification = new FirebaseAdmin.Messaging.Notification
        //        {
        //            Title = dto.Title,
        //            Body = dto.Body
        //        },
        //        Data = new Dictionary<string, string>
        //    {
        //        { "type", dto.Type },
        //        { "refId", dto.RefId ?? "" }
        //    }
        //    };

        //    var result = await FirebaseMessaging.DefaultInstance.SendAsync(message);
        //    return Ok(new { result });
        //}

        // 🔔 Send + Save
        //[Authorize]
        //[HttpPost("push")]
        //public async Task<IActionResult> Create(CreateNotificationDto dto)
        //{
        //    var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        //    if (userIdClaim == null)
        //        return Unauthorized();


        //    // 1. Save to DB
        //    var notification = new Notifications
        //    {
        //        UserId = userIdClaim,
        //        Title = dto.Title,
        //        Body = dto.Body,
        //        Type = dto.Type,
        //        RefId = dto.RefId,
        //        IsRead = false,
        //        CreatedAt = DateTime.Now,
        //    };

        //    _context.Notifications.Add(notification);
        //    await _context.SaveChangesAsync();

        //    // 2. Send FCM
        //    if (!string.IsNullOrEmpty(dto.FcmToken))
        //    {
        //        var message = new Message
        //        {
        //            Token = dto.FcmToken,
        //            Notification = new Notification
        //            {
        //                Title = dto.Title,
        //                Body = dto.Body
        //            },
        //            Data = new Dictionary<string, string>
        //        {
        //            { "type", dto.Type },
        //            { "refId", dto.RefId?.ToString() ?? "" }
        //        }
        //        };

        //        await FirebaseMessaging.DefaultInstance.SendAsync(message);
        //        //await FirebaseMessaging.DefaultInstance.SendAsync(message);
        //    }

        //    return Ok();
        //}

        [Authorize]
        [HttpGet("notify")]
        public async Task<IActionResult> GetNotificationsAsync(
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


            var query = _context.Notifications.Where(p => p.UserId == userIdClaim).Select(r => new
            {
                r.Id,
                r.UserId,
                r.Title,
                r.Body,
                r.Type,
                r.RefId,
                r.IsRead,
                r.CreatedAt,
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
            .Select(x => new NotificationsView
            {
                Id = x.Id,
                UserId = x.UserId ?? "",
                Title = x.Title ?? "",
                Body = x.Body ?? "",
                Type = x.Type ?? "",
                RefId = x.RefId ?? 0,
                IsRead = x.IsRead ?? false,
                CreatedAt = x.CreatedAt,
            })
            .ToListAsync();

            //return Ok(data);
            return Ok(new PagedResult1<NotificationsView>
            {
                Page = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                Data = data
            });





        }

        [Authorize]
        [HttpGet("notifications")]
        public async Task<IActionResult> GetNotifications([FromQuery] NotificationQuery query)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized();

            var notifications = _context.Notifications
                .Where(x => x.UserId == userIdClaim && x.Type == query.Type);

            //// 🔹 Filter by date
            //if (query.FromDate.HasValue)
            //{
            //    var startDate = query.FromDate.Value.Date;
            //    notifications = notifications
            //        .Where(x => x.CreatedAt >= startDate);
            //}

            //if (query.ToDate.HasValue)
            //{
            //    var endDate = query.ToDate.Value.Date.AddDays(1);
            //    notifications = notifications
            //        .Where(x => x.CreatedAt < endDate);
            //}


            // 🔹 Filter by read/unread
            if (query.IsRead.HasValue)
                notifications = notifications.Where(x => x.IsRead == query.IsRead);

            var totalCount = await notifications.CountAsync();

            var data = await notifications
                .OrderByDescending(x => x.CreatedAt)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return Ok(new
            {
                totalCount,
                page = query.Page,
                pageSize = query.PageSize,
                data
            });
        }



        [Authorize]
        [HttpGet("notifications1")]
        public async Task<IActionResult> GetNotifications1([FromQuery] NotificationQuery query)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                return Unauthorized();

            var notifications = _context.Notifications
                .Where(x => x.UserId == userIdClaim && x.Type == query.Type);

            //// 🔹 Filter by date
            //if (query.FromDate.HasValue)
            //{
            //    var startDate = query.FromDate.Value.Date;
            //    notifications = notifications
            //        .Where(x => x.CreatedAt >= startDate);
            //}

            //if (query.ToDate.HasValue)
            //{
            //    var endDate = query.ToDate.Value.Date.AddDays(1);
            //    notifications = notifications
            //        .Where(x => x.CreatedAt < endDate);
            //}


            // 🔹 Filter by read/unread
            if (query.IsRead.HasValue)
                notifications = notifications.Where(x => x.IsRead == query.IsRead);

            var totalCount = await notifications.CountAsync();

            var data = await notifications
                .OrderByDescending(x => x.CreatedAt)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return Ok(new
            {
                totalCount,
                page = query.Page,
                pageSize = query.PageSize,
                data
            });
        }

        //public async Task<IActionResult> GetNotifyByUser()
        //{
        //    var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        //    if (userIdClaim == null)
        //        return Unauthorized();

        //    var list = await _context.Notifications
        //        .Where(x => x.UserId == userIdClaim)
        //        .OrderByDescending(x => x.CreatedAt)
        //        .ToListAsync();

        //    return Ok(list);
        //}

        // ✅ Mark as read
        [HttpPut("{id}/read")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var noti = await _context.Notifications.FindAsync(id);
            if (noti == null) return NotFound();

            noti.IsRead = true;
            await _context.SaveChangesAsync();

            //await _badgeService.SendBadgeUpdate(noti.UserId);

            return Ok();
        }


        [HttpGet("unread-count")]
        public async Task<IActionResult> GetUnreadCount(string userId)
        {
            var count = await _context.Notifications
                .Where(n => n.IsRead == false && n.UserId == userId)
                .CountAsync();

            return Ok(new { count });
        }

        [HttpPost("device/save-token")]
        public async Task<IActionResult> SaveToken([FromBody] SaveDeviceTokenDto dto)
        {
            var device = await _context.Devices
                .FirstOrDefaultAsync(d => d.UserId == dto.UserId && d.device_id == dto.DeviceId);

            if (device == null)
            {
                _context.Devices.Add(new Devices
                {
                    UserId = dto.UserId,
                    device_id = dto.DeviceId,
                    fcm_token = dto.FcmToken,
                    is_active = true,
                    created_at = DateTime.UtcNow
                });
            }
            else
            {
                device.fcm_token = dto.FcmToken;
                device.is_active = true;
                _context.Devices.Update(device);
            }

            await _context.SaveChangesAsync();
            return Ok("Token saved");
        }

    }
}

