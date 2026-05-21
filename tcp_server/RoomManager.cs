using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace tcp_server
{
    public class Room
    {
        public string Id { get; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<Message> messageList = new List<Message>();
        public List<User> userList = new List<User>();

        public Room(string name, string description = "")
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Room name required");
            Id = Guid.NewGuid().ToString();
            Name = name;
            Description = description;
        }

        public void Destroy()
        {
            foreach (var user in userList.ToList())
            {
                userList.Remove(user);
                user.RoomID = null;
            }
        }

        public bool Connect(User user)
        {
            if (userList.Contains(user)) return false;
            userList.Add(user);
            user.RoomID = Id;
            return true;
        }

        public bool Disconnect(User user)
        {
            if (userList.Remove(user))
            {
                user.RoomID = null;
                return true;
            }
            return false;
        }

        public void AddMessage(Message msg) => messageList.Add(msg);
        public void RemoveMessage(Message msg) => messageList.Remove(msg);

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"====== Room: {Name} ({Id}) ======");
            sb.AppendLine($"Description: {Description}");
            sb.AppendLine("Users: " + string.Join(", ", userList.Select(u => u.Username)));
            return sb.ToString();
        }
    }

    internal class RoomManager
    {
        public static List<Room> RoomList = new List<Room>();
        public static void AddRoom(Room room) => RoomList.Add(room);
        public static void RemoveRoom(Room room)
        {
            RoomList.Remove(room);
            room.Destroy();
        }
    }
}