namespace ConsoleApp9.Tasks.Task6;

public static class Task6
{
    public static void Run()
    {
        try
        {
            var product1 = new Product("", 10, 5.5);
            var product2 = new Product("Orange", 5, 5.5);
            var product3 = new Product("Banana", 7, 3.0);

            product1 += 5;
            product2 -= 2;

            Console.WriteLine(product1.Amount);
            Console.WriteLine(product2.Amount);

            Console.WriteLine(product1 > product3);
            Console.WriteLine(product2 < product3);

            Console.WriteLine(product1 != product2);
            Console.WriteLine(product1 != product3);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error " + ex.Message);
        }
    }
}