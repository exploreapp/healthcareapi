using System;
using HealthCare.Models.Context;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Services
{
    public class NotificationService
    {
        private readonly ApplicationDbContext _db;

        public NotificationService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<int> GetUnreadCount(string userId)
        {
            return await _db.Notifications
                .Where(n => n.UserId == userId && n.IsRead != true)
                .CountAsync();
        }
    }
}

