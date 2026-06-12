using UnitConversionApi.Interfaces;

namespace UnitConversionApi.Services;

public class ConversionService : IConversionService
{
    public double Convert(
        string fromUnit,
        string toUnit,
        double value)
    {
        fromUnit = fromUnit.ToLower();
        toUnit = toUnit.ToLower();

        // Length

        if (fromUnit == "meter" && toUnit == "feet")
            return value * 3.28084;

        if (fromUnit == "feet" && toUnit == "meter")
            return value / 3.28084;

        if (fromUnit == "meter" && toUnit == "kilometer")
            return value / 1000;

        if (fromUnit == "kilometer" && toUnit == "meter")
            return value * 1000;

        if (fromUnit == "meter" && toUnit == "centimeter")
            return value * 100;

        if (fromUnit == "centimeter" && toUnit == "meter")
            return value / 100;

        // Weight

        if (fromUnit == "kg" && toUnit == "lb")
            return value * 2.20462;

        if (fromUnit == "lb" && toUnit == "kg")
            return value / 2.20462;

        if (fromUnit == "kg" && toUnit == "gram")
            return value * 1000;

        if (fromUnit == "gram" && toUnit == "kg")
            return value / 1000;

        // Temperature

        if (fromUnit == "celsius" && toUnit == "fahrenheit")
            return (value * 9 / 5) + 32;

        if (fromUnit == "fahrenheit" && toUnit == "celsius")
            return (value - 32) * 5 / 9;

        if (fromUnit == "celsius" && toUnit == "kelvin")
            return value + 273.15;

        if (fromUnit == "kelvin" && toUnit == "celsius")
            return value - 273.15;

        throw new Exception("Unsupported conversion");
    }
}