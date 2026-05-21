using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;


namespace tcp_cilent
{
    class DPS_TCPClient
    {
        private static TcpClient client;
        private static StreamReader sr;
        private static StreamWriter sw;
        private static bool running = true;

        public static void Main(string[] args)
        {
            Int32 port = 13000;
            string serverAddr = args.Length > 0 ? args[0] : "127.0.0.1";

            try
            {
                client = new TcpClient(serverAddr, port);
                Console.WriteLine($"Connected to {serverAddr}:{port}");

                NetworkStream stream = client.GetStream();
                sr = new StreamReader(stream);
                sw = new StreamWriter(stream) { AutoFlush = true };

                // Запускаем поток для получения сообщений
                Thread receiveThread = new Thread(() => MessagesManager.ReceiveMessages(running, sr));
                receiveThread.Start();

                // Основной поток для отправки сообщений
                MessagesManager.SendMessages(running, sw);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                client?.Close();
            }
        }
    }
}
