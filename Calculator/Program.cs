using System.Diagnostics;
using System.Globalization;
using Calculator.Services;
using Calculator.Models;

CalculatorService calculator = new CalculatorService();
HistoryItem historyItem = new HistoryItem();
HistoryService historyService = new HistoryService();
while(true)
{
    Console.WriteLine("================");
    Console.WriteLine("Calculator");
    Console.WriteLine("================");
    Console.WriteLine("1-Add");
    Console.WriteLine("2-Subtract");
    Console.WriteLine("3-Multiply");
    Console.WriteLine("4-Divide");
    Console.WriteLine("0-Exit");
    if (double.TryParse(Console.ReadLine(), out double eingabe))
        if (eingabe == 0)
            Environment.Exit(0);
        else if (eingabe > 4)
            Console.WriteLine("Invalid number");
        else
        {
            Console.WriteLine("Enter number 1: ");
            double a = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter number 2: ");
            double b = double.Parse(Console.ReadLine());
            double result;
            OperationType operation;
            switch (eingabe)
            {
                case 1:
                    operation = OperationType.Add;
                    break;
                case 2:
                    operation = OperationType.Subtract;
                    break;
                case 3:
                    operation = OperationType.Multiply;
                    break;
                case 4:
                    operation = OperationType.Divide;
                    break;
                default:
                    Console.WriteLine("Invalid operation");
                    return;
            }
            switch (operation)
            {
                case OperationType.Add:
                    result = calculator.Add(a, b);
                    Console.WriteLine($"Resault: {result}");
                    historyItem = new HistoryItem
                    {
                        Number1 = a,
                        Number2 = b,
                        Result = result
                    };
                    historyService.LstHistoryItems.Add(historyItem);
                    break;
                case OperationType.Subtract:
                    result = calculator.Substract(a, b);
                    Console.WriteLine($"Resault: {result}");
                    historyItem = new HistoryItem
                    {
                        Number1 = a,
                        Number2 = b,
                        Result = result
                    };
                    historyService.LstHistoryItems.Add(historyItem);
                    break;
                case OperationType.Multiply:
                    result = calculator.Multiply(a, b);
                    Console.WriteLine($"Resault: {result}");
                    historyItem = new HistoryItem
                    {
                        Number1 = a,
                        Number2 = b,
                        Result = result
                    };
                    historyService.LstHistoryItems.Add(historyItem);
                    break;  
                case OperationType.Divide:
                    result = calculator.Divide(a, b);
                    Console.WriteLine($"Resault: {result}");
                    historyItem = new HistoryItem
                    {
                        Number1 = a,
                        Number2 = b,
                        Result = result
                    };
                    historyService.LstHistoryItems.Add(historyItem);
                    break;  
            }   
        }
    else
        Console.WriteLine("invalid number");
}

