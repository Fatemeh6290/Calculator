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
            switch (eingabe)
            {
                case 1:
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
                case 2:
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
                case 3:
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
                case 4:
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

