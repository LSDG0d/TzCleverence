using TzCleverence.Models.Base;

namespace TzCleverence.Models
{
    public class LogSecondType : LogData
    {
        public static char Delimiter => '|';

        public static LogData? Map(string row)
        {
            if (string.IsNullOrWhiteSpace(row)) return null;
            var items = row.Split(Delimiter);
            if (items.Length < 3) return null;
            try
            {
                string? callMethod = null;
                string message = items.Last().Trim();
                if (items.Length > 4)
                {
                    callMethod = items[3].Trim();
                }
                var result = new LogRow
                {
                    LogDateTime = DateTime.Parse(items[0].Trim()),
                    LogLevel = LogLevel.Map(items[1].Trim()),
                    Message = message
                };
                if (!string.IsNullOrEmpty(callMethod))
                {
                    result.CallMethod = callMethod;
                }
                return result;
            }
            catch
            {
                return null;
            }
        }
    }
}
