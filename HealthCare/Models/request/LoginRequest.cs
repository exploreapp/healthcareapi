using System;
namespace HealthCare.Controllers.Models
{
    public record LoginRequest(string Username, string Password, string device_id, string device_name, string fcm_token, string plate_form);
}

