using System;
using System.Threading;
using System.Net;
using System.Net.Sockets;

namespace tcp_server
{
    class DPS_TCPServer
    {
        const int LIMIT = 5;
        public static void Main()
        {
            TcpListener listener = new TcpListener(IPAddress.Any, 13000);
            listener.Start();
            Console.WriteLine("Server started...");

            // Создаём комнаты
            RoomManager.AddRoom(new Room("General", "Main chat"));
            RoomManager.AddRoom(new Room("Game", "For game discussions"));

            for (int i = 0; i < LIMIT; i++)
            {
                Thread t = new Thread(() => GameManager.Loop(listener));
                t.Start();
            }

            Console.WriteLine("Press ENTER to stop...");
            Console.ReadLine();
            listener.Stop();
        }
    }
}