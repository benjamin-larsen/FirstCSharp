namespace ConsoleApp1
{
    internal class Program
    {

        static void Main(string[] args)
        {
            var calculator = new Calculator();

            while (true)
            {
                if (calculator.RequestCalculation())
                {
                    break;
                }
            }

            Console.WriteLine($"\nSlutt Sum: {calculator.Sum}");
        }
    }
}
