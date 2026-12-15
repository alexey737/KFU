using System;
using System.Collections.Generic;
using System.Text;

namespace d;
public class Temperature
{
    public double Celsius { get; private set; }
    public Temperature(double celsius)
    {
        if (celsius < -273.15)
            throw new ArgumentOutOfRangeException(nameof(celsius));
        Celsius = celsius;
    }
    public double ToFahrenheit(double celsius)
    {
        return celsius * 9.0 / 5.0 + 32;
    }
    public double ToKelvin(double celsius)
    {
        return celsius + 273.15;
    }
    public void Increase(double delta)
    {
        Celsius += delta;
    }
    public void Decrease(double delta)
    {
        if (Celsius-delta< -273.15)
            throw new ArgumentOutOfRangeException(nameof(delta));
        Celsius -= delta;
    }
    public override string ToString()
    {
        return $"{Celsius} C";
    }
}
