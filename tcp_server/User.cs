using System;
using System.Net.Sockets;
using System.Net;

public enum Role
{
    None = 0,
    Client = 1,
    Orchestrator = 2,
    System = 3
}

namespace tcp_server
{
    public class User
    {
        public string Id { get; }
        public Socket soc { get; }
        public StreamReader sr;
        public StreamWriter sw;

        public string? Username { get; set; } = null;
        public Role Role { get; set; } = Role.None;
        public bool IsAuthenticated { get; set; } = false;
        public string? RoomID { get; set; } = string.Empty;

        // Новые поля вместо ClientSession
        public DateTime ConnectedAt { get; }
        public EndPoint RemoteEndPoint => soc.RemoteEndPoint;

        public User(TcpListener listener)
        {
            Id = Guid.NewGuid().ToString();
            soc = listener.AcceptSocket();
            ConnectedAt = DateTime.Now;

            Stream s = new NetworkStream(soc);
            sr = new StreamReader(s);
            sw = new StreamWriter(s) { AutoFlush = true };
        }

        public void SetClientNameAndRole(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty");
            Username = username;
            Role = Role.Client;
            IsAuthenticated = true;   // <-- важно!
        }

        public void CloseSession() => soc.Close();
        public string Read() => sr.ReadLine();
        public void Write(string input) => sw.WriteLine(input);
        public override string ToString() => $"User: {Username ?? "System"}, ID: {Id}, Role: {Role}";
    }
}