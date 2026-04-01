using System;
using System.IO;

namespace MessagePublisher
{ 
    class MessagePublisher
    {
        public event Action<string> OnSend;

        public void Send(string text)
        {
            OnSend?.Invoke(text);
        }
    }

    class FileLogger
    {
        public void Log(string msg)
        {
            File.AppendAllText("logPD22.txt", $"[{DateTime.Now:HH:mm}] {msg}\n");
        }
    }

    class Program
    {
        static void Main()
        {
            var pub = new MessagePublisher();
            var logger = new FileLogger();

            pub.OnSend += logger.Log;

            for (int i = 0; i < 4; i++)
            {
                Console.Write("Текст: ");
                string input = Console.ReadLine();
                pub.Send(input);
            }
        }
    }
}