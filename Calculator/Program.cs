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
            
            ExecuteOperation(operation, a, b);
        }
    else
        Console.WriteLine("invalid number");
}

void ExecuteOperation(OperationType op, double a, double b)
{
    double result;
    switch (op)
    {
        case OperationType.Add:
            result = calculator.Add(a, b);
            break;
        case OperationType.Subtract:
            result = calculator.Substract(a, b);
            break;
        case OperationType.Multiply:
            result = calculator.Multiply(a, b);
            break;
        case OperationType.Divide:
            result = calculator.Divide(a, b);
            break;
        default:
            throw new InvalidOperationException();
    }
    HistoryItem historyItem = new HistoryItem
    {
        Number1 = a,
        Number2 = b,
        Operation = op.ToString(),
        Result = result
    };
    historyService.SaveHistory(historyItem);
    Console.WriteLine($"Result: {result}");
}

