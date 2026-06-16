using TzCleverence.Models;

namespace TzCleverence.Services
{
    public static class ThirdTask
    {
        public static void ReadFile(string inputPath = "C:\\Users\\Aleksey_Grabelnikov\\source\\repos\\TzCleverence\\TzCleverence\\AddictionalFiles\\InputFile.txt",
            string outputPath = "C:\\Users\\Aleksey_Grabelnikov\\source\\repos\\TzCleverence\\TzCleverence\\AddictionalFiles\\OutputFile.txt",
            string problemsPath = "C:\\Users\\Aleksey_Grabelnikov\\source\\repos\\TzCleverence\\TzCleverence\\AddictionalFiles\\problems.txt")
        {
            var rows = File.ReadAllLines(inputPath);
            List<string> goodRows = new List<string>();
            List<string> badRows = new List<string>();
            foreach (var row in rows)
            {
                var item = LogRow.Map(row);
                if(item == null)
                {
                    badRows.Add(row);
                    continue;
                }
                goodRows.Add(item.ToString());
            }
            File.WriteAllLines(outputPath, goodRows);
            File.WriteAllLines(problemsPath, badRows);
        }
    }
}
