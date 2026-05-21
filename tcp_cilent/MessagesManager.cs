using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tcp_cilent
{
    internal class MessagesManager
    {
        public static void ReceiveMessages(bool running, StreamReader sr)
        {
            try
            {
                while (running)
                {
                    string line = sr?.ReadLine();
                    if (line == null) break;

                    // Обработка разных типов сообщений
                    if (line.StartsWith("<"))
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine($"{line}");
                        Console.ResetColor();
                    }
                    else if (line.StartsWith("ERROR"))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"ERROR: {line.Substring(line.IndexOf('|') + 1)}");
                        Console.ResetColor();
                        break;
                    }
                    else
                    {
                        Console.WriteLine(line);
                    }
                }
            }
            catch (Exception ex)
            {
                if (running)
                    Console.WriteLine($"Connection lost: {ex.Message}");
            }
            finally
            {
                running = false;
            }
        }

        public static void SendMessages(bool running, StreamWriter sw)
        {

            while (running)
            {
                Console.Write("-> ");
                string message = Console.ReadLine();

                if (message == "/quit")
                {
                    sw?.WriteLine("/quit");
                    running = false;
                    break;
                }

                if (!string.IsNullOrWhiteSpace(message))
                {
                    try
                    {
                        sw?.WriteLine(message);
                    }
                    catch
                    {
                        Console.WriteLine("Failed to send message. Disconnected.");
                        break;
                    }
                }
            }

            Console.WriteLine("Disconnecting...");
        }
    }
}
