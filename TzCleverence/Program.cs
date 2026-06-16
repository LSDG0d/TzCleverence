using TzCleverence.Services;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("First task");
        Console.WriteLine(FirstTask.Compress("aaaaaaaaaaaabbbcdddddddddddd"));
        Console.WriteLine(FirstTask.Decompress("a12b3cd12"));

        Console.WriteLine("\nSecond task");
        var parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = 5 };
        var iterations = Enumerable.Range(1, 5);
        Parallel.Invoke(
            () =>
    {
        Parallel.ForEach(iterations, parallelOptions, _ =>
        {
            Console.WriteLine(SecondTask.GetCount());
        });
    },
            () =>
    {
        Parallel.ForEach(iterations, parallelOptions, _ =>
        {
            SecondTask.AddToCount(1);
        });
    }
        );

        Console.WriteLine("\nThird task");
        ThirdTask.ReadFile();
    }
}