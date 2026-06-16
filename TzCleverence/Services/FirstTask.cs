using System.Text;

namespace TzCleverence.Services
{
    public static class FirstTask
    {
        public static string Compress(string value)
        {
            if (string.IsNullOrEmpty(value)) return value;
            StringBuilder result = new StringBuilder();
            char historyChar = '\0';
            int count = 1;
            foreach (var currentChar in value.ToLower())
            {
                if (currentChar.Equals(historyChar))
                {
                    count++;
                }
                else
                {
                    if (count > 1) { result.Append(count); count = 1; }
                    result.Append(currentChar);
                    historyChar = currentChar;
                }
            }
            if (count > 1) result.Append(count);
            return result.ToString();
        }

        public static string Decompress(string value)
        {
            if (string.IsNullOrEmpty(value)) return value;
            StringBuilder result = new StringBuilder();
            char historyChar = '\0';
            int lastInt = 0;
            bool digitFlag = false;
            foreach (var currentChar in value.ToLower())
            {
                if (char.IsDigit(currentChar))
                {
                    if (digitFlag) { lastInt *= 10; }
                    lastInt += (int)char.GetNumericValue(currentChar);
                    digitFlag = true;
                }
                else
                {
                    if (digitFlag) { result.Append(historyChar, lastInt - 1); }
                    result.Append(currentChar);
                    historyChar = currentChar;
                    lastInt = 0;
                    digitFlag = false;
                }
            }
            if (lastInt > 0) result.Append(historyChar, lastInt - 1);
            return result.ToString();
        }
    }
}
