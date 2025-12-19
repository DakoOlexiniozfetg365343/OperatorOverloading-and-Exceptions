namespace ConsoleApp9.Tasks.Task4;

public static class Task4
{
    public static void Run()
    {
        try
        {
            double[] weekTemperatures = { 20.5, 21.3, 19.8, 22.0, 18.7, 20.1, 19.5 };
            var tempArray = new TemperatureArray(weekTemperatures);

            Console.WriteLine("Temp on Tusday: " + tempArray[(DayOfWeekIndex)1]);

            tempArray[(DayOfWeekIndex)1] = 23.4;
            Console.WriteLine("New temp on tusday: " + tempArray[(DayOfWeekIndex)1]);

            Console.WriteLine("Average: " + tempArray.CalculateAverageTemperature());

            tempArray[(DayOfWeekIndex)7] = 25; // Тут буде Exception
        }
        catch (Exception ex)
        {
            Console.WriteLine("Виникла помилка: " + ex.Message);
        }
    }
}