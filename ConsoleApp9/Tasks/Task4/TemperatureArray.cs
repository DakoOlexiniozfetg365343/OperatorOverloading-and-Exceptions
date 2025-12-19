using ConsoleApp9.Tasks.Task4;

namespace ConsoleApp9;

public class TemperatureArray
{
    public double[] Temperature { get; }
    
    public TemperatureArray(double[] temperature)
    {
        ArgumentNullException.ThrowIfNull(temperature);
        if (temperature.Length != 7)
            throw new ArgumentException("Array must have 7 elements");
        Temperature = temperature;
    }

    public double this[DayOfWeekIndex day]
    {
        get
        {
            ValidateDay(day);
            return Temperature[(int)day];
        }
        set
        {
            ValidateDay(day);
            Temperature[(int)day] = value;
        }
    }

    public double CalculateAverageTemperature()
    {
        return Math.Round(Temperature.Average(), 2);
    }

    private static void ValidateDay(DayOfWeekIndex day)
    {
        if (day is < DayOfWeekIndex.Monday or > DayOfWeekIndex.Sunday)
            throw new ArgumentOutOfRangeException(nameof(day), "Invalid day of week");
    }
}