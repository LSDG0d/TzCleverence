namespace TzCleverence.Models
{
    public class LogLevel
    {
        public LogLevelEnum Level { get; set; }
        public string TextValue { get; set; }

        public static LogLevel Map(string logValue)
        {
            if (string.IsNullOrEmpty(logValue)) return new LogLevel();
            switch (logValue)
            {
                case "INFO":
                    return new LogLevel { Level = LogLevelEnum.INFO, TextValue = "INFO" };
                case "INFORMATION":
                    return new LogLevel { Level = LogLevelEnum.INFO, TextValue = "INFO" };
                case "WARN":
                    return new LogLevel { Level = LogLevelEnum.WARN, TextValue = "WARN" };
                case "WARNING":
                    return new LogLevel { Level = LogLevelEnum.WARN, TextValue = "WARN" };
                case "ERROR":
                    return new LogLevel { Level = LogLevelEnum.ERROR, TextValue = "ERROR" };
                case "DEBUG":
                    return new LogLevel { Level = LogLevelEnum.DEBUG, TextValue = "DEBUG" };
                default:
                    throw new Exception("LogLevel exception");
            }
        }
    }
    public enum LogLevelEnum
    {
        INFO, WARN, ERROR, DEBUG
    }
}
