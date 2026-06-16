using System.Globalization;
using System.Text.RegularExpressions;
using TzCleverence.Models.Base;

namespace TzCleverence.Models
{
    public class LogFirstType : LogData
    {
        public static char Delimiter => ' ';
        private static readonly Regex RegexSpaceFormat = new Regex(
            @"^(\d{2}\.\d{2}\.\d{4}\s+\d{2}:\d{2}:\d{2}\.\d{3})\s+(\w+)\s+(?:([\w\.]+)\s+)?(.*)$",
            RegexOptions.Compiled);
        public static LogData? Map(string row)
        {
            if (string.IsNullOrWhiteSpace(row)) return null;
            try
            {
                var match = RegexSpaceFormat.Match(row.Trim());
                if (!match.Success) return null;
                if (!DateTime.TryParseExact(match.Groups[1].Value, "dd.MM.yyyy HH:mm:ss.fff",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt)) return null;
                var mappedLogLevel = LogLevel.Map(match.Groups[2].Value);
                if (mappedLogLevel == null) return null;
                string callMethod = match.Groups[3].Success ? match.Groups[3].Value : "DEFAULT";
                string message = match.Groups[4].Value.Trim();
                return new LogRow
                {
                    LogDateTime = dt,
                    LogLevel = mappedLogLevel,
                    CallMethod = callMethod,
                    Message = message
                };
            }
            catch
            {
                return null;
            }
        }
    }
}
