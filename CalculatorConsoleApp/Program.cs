namespace CalculatorConsoleApp;

internal class Program
{
    static void Main(string[] args)
    {
        var str = "1+2*2";
        Console.WriteLine(PolishCalculator.CalculateString(str));
    }
}
