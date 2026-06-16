using Microsoft.VisualBasic;

namespace TzCleverence.Models.Base
{
    public abstract class LogData
    {
        public DateTime LogDateTime { get; set; }
        public LogLevel LogLevel { get; set; }
        public string CallMethod { get; set; } = "DEFAULT";
        public string? Message { get; set; }
        public static char Delimiter { get; }
        public static LogData? Map(string row) => null;
        public override string ToString()
        {
            return string.Join(Delimiter,
            LogDateTime.ToString("dd-MM-yyyy HH:mm:ss.fff"),
            LogLevel.TextValue,
            CallMethod,
            Message);
        }
    }
}
