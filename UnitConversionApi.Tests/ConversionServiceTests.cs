using UnitConversionApi.Services;

namespace UnitConversionApi.Tests;

public class ConversionServiceTests
{
    [Fact]
    public void Kg_To_Gram_Should_Return_1000()
    {
        var service = new ConversionService();

        var result = service.Convert("kg", "gram", 1);

        Assert.Equal(1000, result);
    }

    [Fact]
    public void Meter_To_Feet_Should_Return_Correct_Value()
    {
        var service = new ConversionService();

        var result = service.Convert("meter", "feet", 1);

        Assert.Equal(3.28084, result, 5);
    }

    [Fact]
    public void Celsius_To_Fahrenheit_Should_Return_32()
    {
        var service = new ConversionService();

        var result = service.Convert("celsius", "fahrenheit", 0);

        Assert.Equal(32, result);
    }
}