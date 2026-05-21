using System;
using System.Collections.Generic;

namespace tcp_server
{
    class SessionManager
    {
        public static Dictionary<string, User> activeSessions = new Dictionary<string, User>();
        public static readonly object sessionLock = new object();
        public static int totalConnections = 0;
        public static int activeConnections = 0;

        public static void AddSession(User client)
        {
            lock (sessionLock)
            {
                activeSessions[client.Id] = client;
                activeConnections++;
                totalConnections++;
            }

            string idPart = client.Id.Length >= 8 ? client.Id.Substring(0, 8) : client.Id;
            string endpoint = client.RemoteEndPoint?.ToString() ?? "unknown";
            Console.WriteLine($"[+] Client connected: Session[{idPart}] Endpoint:{endpoint}");
        }

        public static void RemoveSession(string sessionId)
        {
            lock (sessionLock)
            {
                if (activeSessions.Remove(sessionId))
                {
                    activeConnections--;
                    string idPart = sessionId.Length >= 8 ? sessionId.Substring(0, 8) : sessionId;
                    Console.WriteLine($"[-] Client disconnected: {idPart}");
                }
            }
        }
    }
}