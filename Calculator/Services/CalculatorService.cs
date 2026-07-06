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
}