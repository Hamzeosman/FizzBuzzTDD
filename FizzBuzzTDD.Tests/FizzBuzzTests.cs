using FizzBuzzTDD.Core;

namespace FizzBuzzTDD.Tests;

public class FizzBuzzTests
{
    [Theory]
    [InlineData(1, "1")]
    [InlineData(2, "2")]
    [InlineData(3, "Fizz")]
    [InlineData(5, "Buzz")]
    [InlineData(6, "Fizz")]
    [InlineData(9, "Fizz")]
    [InlineData(10, "Buzz")]
    [InlineData(15, "FizzBuzz")]
    [InlineData(30, "FizzBuzz")]
    public void GetOutput_VariousNumbers_ReturnsExpected(int number, string expected)
    {
        var fizzBuzz = new FizzBuzz();
        Assert.Equal(expected, fizzBuzz.GetOutput(number));
    }
}
