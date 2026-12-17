using System.Runtime.InteropServices;

public class Menu
{
    public void DisplayMenu()
    {
        Console.WriteLine("=========================");
        Console.WriteLine("     LIBRARY MANAGER     ");
        Console.WriteLine("=========================");
        Console.WriteLine("1- Books");
        Console.WriteLine("2- Readers");
        Console.WriteLine("3- Exit");
        Console.Write("Select an option to manage: ");
        
        int option;
        while (!int.TryParse(Console.ReadLine(), out option) || (option != 1 && option != 2 && option != 3))
        {
            Console.Write("Invalid option. Please enter 1, 2 or 3: ");
        }
        if (option == 1)
        {
            BookManage();
        }
        else if (option == 2)
        {
            ReaderManage();
        }
        else
        {
            Console.WriteLine("Exiting the program...");
            return;
        }
    }
    public void BookManage()
    {
        Console.WriteLine("=========================");
        Console.WriteLine("     BOOK MANAGEMENT     ");
        Console.WriteLine("=========================");
        Console.WriteLine("1- Register new book");
        Console.WriteLine("2- Check available books");
        Console.WriteLine("3- Loan book");
        Console.WriteLine("4- Check book return");
        Console.WriteLine("5- Exit");
        Console.Write("Select an option: ");
        
        int option;
        while (!int.TryParse(Console.ReadLine(), out option) || option < 1 || option > 5)
        {
            Console.Write("Invalid option. Please select a valid option: ");
        }
    }
    public void ReaderManage()
    {
        Console.WriteLine("===========================");
        Console.WriteLine("     READER MANAGEMENT     ");
        Console.WriteLine("===========================");
        Console.WriteLine("1- Register new reader");
        Console.WriteLine("2- Manage readers");
        Console.WriteLine("3- Exit");
        Console.Write("Select an option: ");

        int option;
        while (int.TryParse(Console.ReadLine(), out option) || option < 1 || option > 3)
        {
            Console.WriteLine("Invalid option. Please select a valid option: ");
        }
    }
}