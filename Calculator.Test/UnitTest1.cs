using Calculator.Services;

namespace Calculator.Test;

public class UnitTest1
{
    [Fact]
    public void Add_TwoNumbers_ReturnsSum()
    {
        //Arrange
        CalculatorService calculatorService = new CalculatorService();
        
        //Act
        double result = calculatorService.Add(2, 3);
        
        //Assert
        Assert.Equal(5, result);
    }

    [Fact]
    public void Add_TwoNumbers_ReturnsSubstract()
    {
        //Arrange
        CalculatorService calculatorService = new CalculatorService();
        
        //Act
        double result = calculatorService.Substract(10, 1);
        
        //Assert
        Assert.Equal(9, result);
    }
    
    [Fact]
    public void Add_TwoNumbers_ReturnsMultiply()
    {
        //Arrange
        CalculatorService calculatorService = new CalculatorService();
        
        //Act
        double result = calculatorService.Multiply(2, 3);
        
        //Assert
        Assert.Equal(6, result);
    }

    [Fact]
    public void Add_TwoNumbers_ReturnsDivide()
    {
        //Arrange
        CalculatorService calculatorService = new CalculatorService();
        
        //Act
        double result = calculatorService.Divide(10, 2);
        
        //Assert
        Assert.Equal(5, result);
    }
}