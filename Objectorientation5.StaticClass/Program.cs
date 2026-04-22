namespace Objectorientation5.StaticClass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"2 + 3 = {Calculator.Add(2, 3)}");
            Console.WriteLine($"10 - 4 = {Calculator.Subtract(10, 4)}");
            Console.WriteLine($"6 * 7 = {Calculator.Multiply(6, 7)}");
            Console.WriteLine($"20 / 5 = {Calculator.Divide(20, 5)}");
        }
    }
}
