using ConsoleApp9.Tasks;
using ConsoleApp9.Tasks.Task1;
using ConsoleApp9.Tasks.Task2;
using ConsoleApp9.Tasks.Task3;
using ConsoleApp9.Tasks.Task4;
using ConsoleApp9.Tasks.Task5;
using ConsoleApp9.Tasks.Task6;

Console.WriteLine("Виберіть завдання (1–7):");
var choice = Console.ReadLine();

switch (choice)
{
    case "1": Task1.Run(); break;
    case "2": Task2.Run(); break;
    case "3": Task3.Run(); break;
    case "4": Task4.Run(); break;
    case "5": Task5.Run(); break;
    case "6": Task6.Run(); break;
    default:
        Console.WriteLine("Невідоме завдання");
        break;
}