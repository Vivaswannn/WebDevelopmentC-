using System;
using System.IO;

namespace Hospital.Infrastructure.Logging
{
    public static class Logger
    {
        public static void Log(Exception ex)
        {
            File.AppendAllText("errorlog.txt",
                $"{DateTime.Now} | {ex.Message} | {ex.StackTrace}{Environment.NewLine}");
        }
    }
}
