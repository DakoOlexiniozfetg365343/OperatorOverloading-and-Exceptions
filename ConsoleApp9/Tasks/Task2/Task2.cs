namespace ConsoleApp9.Tasks.Task2;

public static class Task2
{
    public static void Run()
    { try
        {
            var shop = new Shop
            {
                NameOfShop = "Hentai",
                PhoneNumberOfShop = "+380667635479",
                EmailOfShop = "test@example.com",
                DescriptionOfProfileShop = "something special",
                AddressOfShop = "Kyiv, Main Street 5",
                AreaOfShop = -120,
            };

            shop.PrintInformation();

        }
        catch (Exception ex)
        {
            Console.WriteLine("Error while creating a shop: " + ex.Message);
        }

    }
}