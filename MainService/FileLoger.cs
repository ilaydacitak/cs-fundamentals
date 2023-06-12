using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MainService
{
    public class FileLoger
    {
        public class FileLogger
        {
            private static FileLogger _instance;
            public static FileLogger Instance => _instance ?? (_instance = new FileLogger());
            public static void WriteLog(string message)
            {
                var logFilePath = @"C:\Users\ilayda.citak\source\repos\ConsoleService_1\ConsoleService_1\bin\Debug\Log.txt";
                Directory.CreateDirectory(Path.GetDirectoryName(logFilePath));
                string formattedMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}\n";
                File.AppendAllText(logFilePath, formattedMessage);
                Console.WriteLine(message);
            }

        }
    }
}
