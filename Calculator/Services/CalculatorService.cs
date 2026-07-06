using Calculator.Models;

namespace Calculator.Services;

public class CalculatorService
{
    public double Add(double x, double y)
    {
        return x + y;
    }

    public double Substract(double x, double y)
    {
        return x - y;
    }

    public double Multiply(double x, double y)
    {
        return x * y;
    }

    public double Divide(double x, double y)
    {
        if (y == 0)
        {
            Console.WriteLine("Division by zero");
            return 0;
        }

        return x / y;
    }
    public double Calculate(OperationType op, double a, double b)
    {
        double result;
        switch (op)
        {
            case OperationType.Add:
                result = Add(a, b);
                break;
            case OperationType.Subtract:
                result = Substract(a, b);
                break;
            case OperationType.Multiply:
                result = Multiply(a, b);
                break;
            case OperationType.Divide:
                result = Divide(a, b);
                break;
            default:
                throw new InvalidOperationException();
        }
        return result;
    }
}