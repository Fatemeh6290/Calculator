using Calculator.Services;
using Calculator.Models;

CalculatorService calculator = new CalculatorService(); 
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
    Console.WriteLine("5-Show History");
    Console.WriteLine("6-Clear History");
    Console.WriteLine("0-Exit");
    if (int.TryParse(Console.ReadLine(), out int eingabe))
        if (eingabe == 0)
            break;
        else if (eingabe > 6)
            Console.WriteLine("Invalid number");
        else if (eingabe == 5)
            historyService.ViewHistory();
        else if (eingabe == 6)
            historyService.ClearHistoryItem();
        else
        {
            Console.WriteLine("Enter number 1: ");
            if (!double.TryParse(Console.ReadLine(), out double a))
            {
                Console.WriteLine("Invalid number");
                continue;
            }
            Console.WriteLine("Enter number 2: ");
            if (!double.TryParse(Console.ReadLine(), out double b))
            {
                Console.WriteLine("Invalid number");
                continue;
            }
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
                    throw new InvalidOperationException();
            }

            string symbol = operation switch
            {
                OperationType.Add => "+",
                OperationType.Subtract => "-",
                OperationType.Multiply => "*",
                OperationType.Divide => "/",
                _ => throw new InvalidOperationException()
            };
            try
            {
                ExecuteOperation(operation, a, b, symbol);
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Division by zero");
            }
        }
    else
        Console.WriteLine("invalid number");
}
void ExecuteOperation(OperationType op, double a, double b, string symbol)
{
    double result = calculator.Calculate(op, a, b);
    HistoryItem historyItem = new HistoryItem
    {
        Number1 = a,
        Number2 = b,
        Operation = symbol,
        Result = result
    };
    historyService.SaveHistory(historyItem);
    Console.WriteLine($"Result: {result}");
}

