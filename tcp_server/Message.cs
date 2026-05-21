using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace tcp_server
{
    public class Message
    {
        public string Text { get; set; }
        public string UserID { get; set; }
        public DateTime Timestamp { get; }
        public int Grade { get; private set; }

        public Message(string text, string userID)
        {
            Text = text ?? throw new ArgumentNullException(nameof(text));
            UserID = userID ?? throw new ArgumentNullException(nameof(userID));
            Timestamp = DateTime.UtcNow;
            Grade = CalculateGrade(text);
        }

        private int CalculateGrade(string text)
        {
            if (string.IsNullOrEmpty(text))
                return 0;

            if (text.Contains("a"))
                return 1;
            else if (text.Contains("b"))
                return 2;
            else
                return 3;
        }
        
        public string AllData()
        {
            return $"[{Timestamp:HH:mm:ss}] User {UserID}: {Text} (Grade: {Grade})";
        }

        public override string ToString()
        {
            return $"{Text}";
        }
    }
}