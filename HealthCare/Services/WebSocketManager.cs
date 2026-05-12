using System;
using System.Collections.Concurrent;
using System.Net.WebSockets;

namespace HealthCare.Services
{
    public static class WebSocketManager
    {
        private static ConcurrentDictionary<string, WebSocket> _sockets = new();

        public static void Add(string userId, WebSocket socket)
        {
            _sockets[userId] = socket;
        }

        public static void Remove(string userId)
        {
            _sockets.TryRemove(userId, out _);
        }

        public static WebSocket? Get(string userId)
        {
            _sockets.TryGetValue(userId, out var socket);
            return socket;
        }
    }
}

