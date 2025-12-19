
namespace ConsoleApp9.Tasks.Task1;

public static class Task1
{
    public static void Run()
    {
        Magazine magazine = new Magazine();
        try
        {
            magazine.NameOfMagazine = "Hentai";
            magazine.YearOfPublishing = 2020;
            magazine.EmailOfMagazine = "123"; //це я  написав щоб продемонструвати try catch
            magazine.PhoneNumber = "+380667635479";
            magazine.EmployeesCount = 5;
            magazine.MagazineDescription = "something special";
            
            
            magazine.PrintInformation();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error while creating a magazine " + ex.Message);
        }
    }
}