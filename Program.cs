using System;
using System.Collections.Generic;
using PriorityOperation;
using OpertaionClasses;

namespace ConsoleApp2
{
    class Program
    {
        class Calculator
        {
            private Stack<double> numbers = new Stack<double>();
            private Stack<string> operations = new Stack<string>();
            private Priority priority = new Priority();

            public void PushNumber(double num)
            {
                numbers.Push(num);
            }

            public void PushOperation(string op)
            {
                while (operations.Count > 0 && priority.GetPriority(operations.Peek()) >= priority.GetPriority(op))
                {
                    ExecuteTopOperation();
                }
                operations.Push(op);
            }

            private void ExecuteTopOperation()
            {
                if (operations.Count == 0 || numbers.Count < 2)
                    return;

                string op = operations.Pop();
                double num2 = numbers.Pop();
                double num1 = numbers.Pop();

                Operation operation = null;

                if (op == "+") operation = new Sum();
                else if (op == "-") operation = new Sub();
                else if (op == "*") operation = new Mul();
                else if (op == "/") operation = new Div();

                if (operation != null)
                {
                    operation.Num1 = num1;
                    operation.Num2 = num2;
                    double result = operation.Excution();
                    numbers.Push(result);
                }
            }

            public double GetResult()
            {
                while (operations.Count > 0)
                {
                    ExecuteTopOperation();
                }

                return numbers.Count > 0 ? numbers.Pop() : 0;
            }

            public double EvaluateExpression(string expr)
            {
                string numberBuffer = "";

                for (int i = 0; i < expr.Length; i++)
                {
                    char c = expr[i];

                    if (char.IsDigit(c) || c == '.')
                    {
                        numberBuffer += c;
                    }
                    else if (priority.IsOperator(c.ToString()))
                    {
                        if (numberBuffer != "")
                        {
                            PushNumber(double.Parse(numberBuffer));
                            numberBuffer = "";
                        }

                        PushOperation(c.ToString());
                    }
                }

                if (numberBuffer != "")
                {
                    PushNumber(double.Parse(numberBuffer));
                }

                return GetResult();
            }

            // **************** Scientific Operations ****************
            public enum SciOperations { Sin = 1, Cos, Tan, Ln, Log, Sqrt }

            public double ExecuteScientificOperation(SciOperations op, double number)
            {
                switch (op)
                {
                    case SciOperations.Sin:
                        return Math.Sin(number);
                    case SciOperations.Cos:
                        return Math.Cos(number);
                    case SciOperations.Tan:
                        return Math.Tan(number);
                    case SciOperations.Ln:
                        return Math.Log(number);
                    case SciOperations.Log:
                        return Math.Log10(number);
                    case SciOperations.Sqrt:
                        return Math.Sqrt(number);
                    default:
                        throw new Exception("Invalid operation");
                }
            }
        }

        static void Main()
        {
            Calculator calc = new Calculator();

            Console.WriteLine("Enter a normal expression (example: 2+3*4-5): ");
            string input = Console.ReadLine();
            double normalResult = calc.EvaluateExpression(input);
            Console.WriteLine($"Normal Result = {normalResult}");

            Console.WriteLine("Do you want scientific calculation? (yes/no)");
            string answer = Console.ReadLine().ToLower();

            if (answer == "yes")
            {
                Console.WriteLine("Choose operation: 1.Sin 2.Cos 3.Tan 4.Ln 5.Log 6.Sqrt");
                int choice = int.Parse(Console.ReadLine());
                Calculator.SciOperations op = (Calculator.SciOperations)choice;

                Console.WriteLine("Enter number:");
                double num = double.Parse(Console.ReadLine());

                double sciResult = calc.ExecuteScientificOperation(op, num);
                Console.WriteLine($"Scientific Result = {sciResult}");
            }
        }
    }
}
