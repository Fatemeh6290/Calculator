using System.Diagnostics;
using System.Globalization;
using Calculator.Services;

CalculatorService calculator = new CalculatorService();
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

            switch (eingabe)
            {
                case 1:
                    Console.WriteLine($"Resault: {calculator.Add(a, b)}");
                    break;
                case 2:
                    Console.WriteLine($"Resault: {calculator.Substract(a, b)}");
                    break;
                case 3:
                    Console.WriteLine($"Resault: {calculator.Multiply(a, b)}");
                    break;    
                case 4:
                    Console.WriteLine($"Resault: {calculator.Divide(a, b)}");
                    break;   
            }   
        }
    else
        Console.WriteLine("invalid number");
    
    
}

