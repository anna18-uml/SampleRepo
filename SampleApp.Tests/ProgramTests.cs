using SampleApp;
using Xunit;

namespace SampleApp.Tests;

public class ProgramTests
{
    [Theory]
    [InlineData(1, 2, 3)]
    [InlineData(-1, 1, 0)]
    [InlineData(0, 0, 0)]
    public void Add_ReturnsExpectedSum(int a, int b, int expected)
    {
        var result = Program.Add(a, b);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(2, true)]
    [InlineData(3, false)]
    [InlineData(0, true)]
    [InlineData(-4, true)]
    public void IsEven_ReturnsExpectedResult(int input, bool expected)
    {
        var result = Program.IsEven(input);

        Assert.Equal(expected, result);
    }
}
