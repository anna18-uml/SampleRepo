namespace SampleApp;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Hello from SampleApp!");
    }

    public static int Add(int a, int b) => a + b;

    public static bool IsEven(int number) => number % 2 == 0;
}
