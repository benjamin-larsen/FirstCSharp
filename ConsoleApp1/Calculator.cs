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
            End
        }

        private double sum = 0.00;

        public double Sum { 
            get { return sum; }
        }

        private OperatorType RequestType() {
            while (true) {
                Console.Write("Velg en operator (add, subtract, multiply, divide, eller end): ");
                var input = Console.ReadLine();
                
                switch (input)
                {
                    case "add":
                        return OperatorType.Add;
                    case "subtract":
                        return OperatorType.Subtract;
                    case "multiply":
                        return OperatorType.Multiply;
                    case "divide":
                        return OperatorType.Divide;
                    case "end":
                        return OperatorType.End;
                    default:
                        Console.WriteLine("Ugyldig operator. Prøv igjen.");
                        break;
                }
            }
        }

        private double RequestValue(OperatorType type) {
            while (true) {
                Console.Write("Skriv verdi: ");
                var input = Console.ReadLine();

                if (double.TryParse(input, out double value)) {
                    return value;
                }

                Console.WriteLine("Ugyldig verdi. Prøv igjen.");
            }
        }

        public bool RequestCalculation()
        {
            Console.WriteLine($"Current Sum: {sum}.");
            var type = RequestType();

            if (type == OperatorType.End)
            {
                return true;
            }

            var value = RequestValue(type);

            Add(value, type);

            return false;
        }

        public void Add(double value, OperatorType operation)
        {
            switch(operation)
            {
                case OperatorType.Add:
                    sum += value;
                    break;

                case OperatorType.Subtract:
                    sum -= value;
                    break;

                case OperatorType.Multiply:
                    sum *= value;
                    break;

                case OperatorType.Divide:
                    sum /= value;
                    break;
            }
        }
    }
}
