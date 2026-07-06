using Calculator.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Calculator.Tests;

public class CalculatorTests
{
    public void Add_TwoNumbers_ReturnsCorrectResult
    {
        //Arrange
        CalculatorService calculatorService = new CalculatorService();
        
        //Act
        double result = calculatorService.Add(2, 3);
        
        //Assert
        Assert.AreEqual(5, result);
    }
}
