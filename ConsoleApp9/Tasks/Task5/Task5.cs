namespace ConsoleApp9.Tasks.Task5;

public static class Task5
{
    public static void Run()
    {
        try
        {
            var f1 = new Fraction(1, 2);
            var f2 = new Fraction(3, 4);

            var sum = f1 + f2;
            var diff = f1 - f2;
            var prod = f1 * f2;
            var div = f1 / f2;

            Console.WriteLine("f1: " + f1);
            Console.WriteLine("f2: " + f2);
            Console.WriteLine("Sum: " + sum);
            Console.WriteLine("Difference: " + diff);
            Console.WriteLine("Product: " + prod);
            Console.WriteLine("Division: " + div);

            Console.WriteLine("f1 == f2: " + (f1 == f2));
            Console.WriteLine("f1 != f2: " + (f1 != f2));

            var f3 = new Fraction(2, 4);
            Console.WriteLine("f3: " + f3);
            Console.WriteLine("f1 == f3: " + (f1 == f3));
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}