using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public class Calculator
    {
        public enum OperatorType
        {
            Add,
            Subtract,
            Multiply,
            Divide,
            End,
            Invalid
        }

        private double _sum = 0.00;

        public double Sum { 
            get { return _sum; }
        }

        private static OperatorType RequestType() {
            while (true) {
                Console.Write("Velg en operator (add, subtract, multiply, divide, eller end): ");
                Console.Out.Flush();
                OperatorType input = Console.ReadLine() switch {
                    "add" => OperatorType.Add,
                    "subtract" => OperatorType.Subtract,
                    "multiply" => OperatorType.Multiply,
                    "divide" => OperatorType.Divide,
                    "end" => OperatorType.End,
                    _   => OperatorType.Invalid
                };

                if (input != OperatorType.Invalid)
                {
                    return input;
                }
                
                Console.WriteLine("Ugyldig operator. Prøv igjen.");
            }
        }

        private static double RequestValue(OperatorType type) {
            while (true) {
                Console.Write("Skriv verdi: ");
                Console.Out.Flush();
                var input = Console.ReadLine();

                if (double.TryParse(input, out double value)) {
                    return value;
                }

                Console.WriteLine("Ugyldig verdi. Prøv igjen.");
            }
        }

        public bool RequestCalculation()
        {
            Console.WriteLine($"Current Sum: {_sum}.");
            var type = RequestType();

            if (type == OperatorType.End)
            {
                return true;
            }

            var value = RequestValue(type);

            ApplyOperation(value, type);

            return false;
        }

        public void ApplyOperation(double value, OperatorType operation)
        {
            switch(operation)
            {
                case OperatorType.Add:
                    _sum += value;
                    break;

                case OperatorType.Subtract:
                    _sum -= value;
                    break;

                case OperatorType.Multiply:
                    _sum *= value;
                    break;

                case OperatorType.Divide:
                    _sum /= value;
                    break;
            }
        }
    }
}
