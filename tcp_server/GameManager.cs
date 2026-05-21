using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Linq;

namespace tcp_server
{
    class GameManager
    {

        public static bool IsRoomReady()
        {
            lock (SessionManager.sessionLock)
            {
                return SessionManager.activeSessions.Values.Count(s => s.IsAuthenticated) >= 2;
            }
        }

        private static void CmdHelp(User client)
        {
            client.Write(@"
Available commands:
/help                                  - Show this help
/msg <text>                            - Send a message to current room
/ls -us                                - List users in current room
/clear                                 - Clear console
/show msg [sort]                       - Show chat history (optionally sorted by text)
/rooms                                 - List all rooms
/connect <roomId>                      - Join a room
/disconnect                            - Leave current room
/create_room <name> [description]      - Create a new room (description optional)
/delete_room <roomId>                  - Delete a room (kicks all users)
/exit                                  - Disconnect from server
");
        }

        private static void CmdBroadcastMessage(User client, string text_string)
        {
            string text = $"<{client.Username}>: {text_string}";
            Room room = RoomManager.RoomList.Find(r => r.Id == client.RoomID);
            room?.AddMessage(new Message(text, client.Id));

            lock (SessionManager.sessionLock)
            {
                foreach (var s in SessionManager.activeSessions.Values)
                {
                    if (s == client) continue;
                    if (s.IsAuthenticated && s.RoomID == client.RoomID)
                    {
                        try { s.sw.WriteLine(text); } catch { }
                    }
                }
            }
        }

        private static void CmdListUsers(User client)
        {
            var room = RoomManager.RoomList.Find(r => r.Id == client.RoomID);
            if (room == null) { client.Write("You are not in any room."); return; }
            string text = "USERS in this room:\n" + string.Join("\n", room.userList.Select(u => u.Username));
            client.Write(text);
        }

        private static void CmdClear(User client)
        {
            client.Write(new string('\n', 40));
        }

        private static void CmdShowAllMsg(User client)
        {
            Room room = RoomManager.RoomList.Find(r => r.Id.Equals(client.RoomID));
            var sorted_messgeslist = room.messageList.OrderBy(obj => obj.Timestamp).ToList();

            string full_text = "";

            foreach (var t in sorted_messgeslist)
            {
                full_text += t + "\n";
            }
            client.Write(full_text);
        }

        private static void CmdShowAllMsgSorted(User client)
        {
            Room room = RoomManager.RoomList.Find(r => r.Id.Equals(client.RoomID));
            var sorted_messgeslist = room.messageList.OrderBy(obj => obj.Text).ToList();

            string full_text = "";

            foreach (var t in sorted_messgeslist)
            {
                full_text += t + "\n";
            }
            client.Write(full_text);
        }

        private static void CmdShowRooms(User client)
        {
            foreach (Room room in RoomManager.RoomList)
            {
                client.Write(room.ToString());
            }
        }

        private static void CmdConnect(User client, string roomID)
        {
            Room room = RoomManager.RoomList.Find(r => r.Id.Equals(roomID));
            room.Connect(client);
        }

        private static void CmdDisconnect(User client)
        {
            Room room = RoomManager.RoomList.Find(r => r.Id.Equals(client.RoomID));
            room.Disconnect(client);
        }

        private static void CmdCreateRoom(User client, string argsString)
        {
            // argsString содержит всё, что введено после "/create_room "
            // Формат: имя_комнаты [описание]
            // Описание может быть многословным, поэтому делим на 2 части
            string[] parts = argsString.Split(new[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
            {
                client.Write("Usage: /create_room <name> [description]");
                return;
            }

            string roomName = parts[0];
            string description = parts.Length > 1 ? parts[1] : "";

            if (string.IsNullOrWhiteSpace(roomName))
            {
                client.Write("Error: Room name cannot be empty.");
                return;
            }

            bool exists = RoomManager.RoomList.Any(r => r.Name.Equals(roomName, StringComparison.OrdinalIgnoreCase));
            if (exists)
            {
                client.Write($"Room '{roomName}' already exists.");
                return;
            }

            Room newRoom = new Room(roomName, description);
            RoomManager.AddRoom(newRoom);
            client.Write($"Room '{roomName}' created successfully. ID: {newRoom.Id}");
            if (!string.IsNullOrEmpty(description))
                client.Write($"Description: {description}");
        }

        private static void CmdDeleteRoom(User client, string roomId)
        {
            if (string.IsNullOrWhiteSpace(roomId))
            {
                client.Write("Error: Room ID cannot be empty.");
                return;
            }

            Room room = RoomManager.RoomList.Find(r => r.Id == roomId);
            if (room == null)
            {
                client.Write($"Room with ID '{roomId}' not found.");
                return;
            }

            string roomName = room.Name;
            RoomManager.RemoveRoom(room);
            client.Write($"Room '{roomName}' (ID: {roomId}) has been deleted. All users disconnected.");
        }


        private static bool CmdList(User client, string cmd_string)
        {
            var args = cmd_string.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (args.Length == 0) return false;

            switch (args[0])
            {
                case "/help":
                    CmdHelp(client);
                    return false;

                case "/msg":
                    if (client.RoomID == string.Empty || client.RoomID == null)
                    {
                        client.Write("You are not in any room.");
                    }
                    else
                    {
                        string message = string.Join(" ", args, 1, args.Length - 1);
                        CmdBroadcastMessage(client, message);
                    }
                    return false;

                case "/ls":

                    if (args[1] == "-us")
                    {
                        if (client.RoomID == string.Empty)
                        {
                            client.Write("You are not in any room.");
                        }
                        else
                        {
                            CmdListUsers(client);
                        }
                    }
                    else
                    {
                        client.Write("Announe command use '/help' to see all available commands");
                    }
                    return false;

                case "/clear":
                    CmdClear(client);
                    return false;

                case "/show":
                    if (string.IsNullOrEmpty(client.RoomID)) client.Write("You are not in any room.");
                    else if (args.Length < 2) client.Write("Usage: /show msg [sort]");
                    else if (args[1] == "msg")
                    {
                        if (args.Length > 2 && args[2] == "sort")
                            CmdShowAllMsgSorted(client);
                        else
                            CmdShowAllMsg(client);
                    }
                    else client.Write("Unknown command. Use /help");
                    return false;

                case "/rooms":
                    CmdShowRooms(client);
                    return false;

                case "/connect":
                    string roomID = args[1];
                    CmdConnect(client, roomID);
                    return false;

                case "/disconnect":
                    CmdDisconnect(client);
                    return false;

                case "/create_room":
                    if (args.Length < 2) client.Write("Usage: /create_room <name> [description]");
                    else CmdCreateRoom(client, string.Join(" ", args, 1, args.Length - 1));
                    return false;

                case "/delete_room":
                    if (args.Length < 2) client.Write("Usage: /delete_room <roomId>");
                    else CmdDeleteRoom(client, args[1]);
                    return false;

                case "/exit":
                    return true;

                default:
                    client.Write("Announe command use '/help' to see all available commands");
                    return false;
            }
        }


        public static void Loop(TcpListener listener)
        {
            while (true)
            {
                User client = new User(listener);
                SessionManager.AddSession(client);
                try
                {
                    client.Write("Welcome to the DPS!\nYou aren't authenticated.\nPlease enter your username:");
                    while (true)
                    {
                        string? input = client.Read();
                        if (input == null) break;
                        if (!client.IsAuthenticated)
                        {
                            try
                            {
                                client.SetClientNameAndRole(input); // теперь внутри ставит IsAuthenticated = true
                                client.Write($"Welcome, {client.Username}!");
                            }
                            catch { client.Write("Empty username. Try again:"); }
                        }
                        else
                        {
                            if (CmdList(client, input)) break;
                        }
                    }
                }
                catch (Exception e) { Console.WriteLine($"ERROR: {e.Message}"); }
                finally
                {
                    SessionManager.RemoveSession(client.Id);
                    client.CloseSession();
                }
            }
        }
    }
}
