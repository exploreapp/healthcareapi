using System;
using Newtonsoft.Json;
using System.Net.WebSockets;
using System.Text;

namespace HealthCare.Services
{
    public class BadgeService
    {
        private readonly NotificationService _notificationService;

        public BadgeService(NotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public async Task SendBadgeUpdate(string userId)
        {
            var socket = WebSocketManager.Get(userId);
            if (socket != null && socket.State == WebSocketState.Open)
            {
                int count = await _notificationService.GetUnreadCount(userId);

                var json = JsonConvert.SerializeObject(new { unreadCount = count });
                var bytes = Encoding.UTF8.GetBytes(json);

                await socket.SendAsync(
                    new ArraySegment<byte>(bytes),
                    WebSocketMessageType.Text,
                    true,
                    CancellationToken.None);
            }
        }
    }
}

