using TzCleverence.Models.Base;

namespace TzCleverence.Models
{
    public class LogRow : LogData
    {
        public static char Delimiter { get => '\t'; }

        public static LogData? Map(string row)
        {
            var result = LogFirstType.Map(row);
            if (result == null)
            {
                result = LogSecondType.Map(row);
            }
            if (result == null) return null;
            return (LogRow)result;
        }
    }
}
