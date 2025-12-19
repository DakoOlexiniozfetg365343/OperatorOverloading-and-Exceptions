namespace ConsoleApp9.Tasks.Task3;

public static class Task3
{
    public static void Run()
    {
        try
        {
            var list = new ListOfBooks();

            var book1 = new Book("1984", "George Orwell", 1949);
            var book2 = new Book("Brave New World", "Aldous Huxley", 1932);

        
            list += book1;
            list += book2;

            Console.WriteLine("Books after adding:");
            list.PrintBooks();
            Console.WriteLine();

           
            Console.WriteLine("Contains 1984? " +
                              list.Contains(new Book("1984", "George Orwell", 1949)));
            Console.WriteLine();

            
            Console.WriteLine("Trying to access invalid index...");
            Console.WriteLine(list[5]); // тут навмисно зробив помилку
        }
        catch (Exception ex)
        {
            Console.WriteLine("ERROR:");
            Console.WriteLine(ex.Message);
        }
        
    }
}