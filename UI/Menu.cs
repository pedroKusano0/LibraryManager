using System.Runtime.CompilerServices;

public class Menu
{
    private Library library;
    public Menu(Library library)
    {
        this.library = library;
    }
    public void DisplayMenu()
    {
        while (true)
        {
            Console.WriteLine("=========================");
            Console.WriteLine("     LIBRARY MANAGER     ");
            Console.WriteLine("=========================");
            Console.WriteLine("1- Books");
            Console.WriteLine("2- Readers");
            Console.WriteLine("3- Exit");
            Console.Write("Select an option: ");

            int option;
            while (!int.TryParse(Console.ReadLine(), out option) ||
                (option != 1 && option != 2 && option != 3))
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

            Console.Clear();
        }
    }
    public void BookManage()
    {
        while (true)
        {
            Console.WriteLine("=========================");
            Console.WriteLine("     BOOK MANAGEMENT     ");
            Console.WriteLine("=========================");
            Console.WriteLine("1- Register new book");
            Console.WriteLine("2- Manage books");
            Console.WriteLine("3- Loan book");
            Console.WriteLine("4- Return book");
            Console.WriteLine("5- Go back to menu");
            Console.Write("Select an option: ");

            int option;
            while (!int.TryParse(Console.ReadLine(), out option) || option < 1 || option > 5)
            {
                Console.Write("Invalid option. Please select a valid option: ");
            }

            if (option == 1)
            {
                NewBook();
            }
            else if (option == 2)
            {
                library.ListBooks();
            }
            else if (option == 3)
            {
                LoanBook();
            }
            else if (option == 4)
            {
                ReturnBook();
            }
            else if (option == 5)
            {   
                return;
            }

            Console.WriteLine("\nPress any key to continue.");
            Console.ReadKey();
            Console.Clear();
        }
    }

    public void NewBook()
    {
        Console.WriteLine("===========================");
        Console.WriteLine("     REGISTER NEW BOOK     ");
        Console.WriteLine("===========================");
        string name;
        while (true)
        {
            Console.Write("Enter the name of the book: ");
            name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Invalid name. Please try again.");
                continue;
            }
            break;
        }
        string author;
        while (true)
        {
            Console.Write("Enter the name of the book's author: ");
            author = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(author))
            {
                Console.WriteLine("Invalid name. Please try again.");
                continue;
            }
            break;
        }
        int year;
        while (true)
        {
            Console.Write("Enter the year of the book: ");
            if (!int.TryParse(Console.ReadLine(), out year) || year < 1 || year > 2027)
            {
                Console.WriteLine("Invalid year. Please try again.");
                continue;
            }
            break;
        }

        Book book = new Book(name, author, year);
        library.AddBook(book);
        Console.WriteLine("Book registered successfully.");
    }
    public void LoanBook()
    {
        Console.WriteLine("===================");
        Console.WriteLine("     LOAN BOOK     ");
        Console.WriteLine("===================");

        Console.WriteLine("Books Available:");
        library.ListBooks();

        int bookId;

        while (true)
        {
            Console.Write("Enter the ID of the book to be lent: ");

            if (!int.TryParse(Console.ReadLine(), out bookId) || bookId < 1)
            {
                Console.WriteLine("Invalid ID. Try again.");
                continue;
            }

            break;
        }

        Book? book = library.FindBookById(bookId);

        if (book == null)
        {
            Console.WriteLine("Book not found.");
            return;
        }

        if (!book.IsAvailable)
        {
            Console.WriteLine("This book is not available.");
            return;
        }

        Console.WriteLine("Book found.");

        Console.WriteLine("\nRegistered readers:");
        library.ListReaders();

        int readerId;

        while (true)
        {
            Console.Write("Enter the ID of the reader who will be borrowing: ");

            if (!int.TryParse(Console.ReadLine(), out readerId) || readerId < 1)
            {
                Console.WriteLine("Invalid ID. Try again.");
                continue;
            }

            break;
        }

        Reader? reader = library.FindReaderById(readerId);

        if (reader == null)
        {
            Console.WriteLine("Reader not found.");
            return;
        }

        bool success = library.AddLoan(book, reader);

        if (success)
        {
            Console.WriteLine("Loan successfully processed.");
        }
        else
        {
            Console.WriteLine("Unable to process the loan.");
        }
    }
    public void ReturnBook()
    {
        Console.WriteLine("=====================");
        Console.WriteLine("     RETURN BOOK     ");
        Console.WriteLine("=====================");

        Console.WriteLine("Active loans: ");
        library.ListLoans();

        int loanId;

        while (true)
        {
            Console.WriteLine("Enter the id of the loan to be returned: ");
            if (!int.TryParse(Console.ReadLine(), out loanId) || loanId < 1)
            {
                Console.WriteLine("Invalid ID. Try again.");
                continue;
            }

            break;
        }

        Loan? loan = library.FindLoanById(loanId);
        if (loan == null)
        {
            Console.WriteLine("Loan not found.");
            return;
        }
        Console.WriteLine("Loan selected informations: ");
        Console.WriteLine($"Loan id: {loan.LoanId}");
        Console.WriteLine($"Book name: {loan.Book.BookName}");
        Console.WriteLine($"Reader name: {loan.Reader.ReaderName}");
        
        string answer;
        while(true)
        {
            Console.WriteLine("\nAre you sure you want to return this book and delete this loan? (y/n)");
            answer = Console.ReadLine()?.ToLower();
            if (string.IsNullOrWhiteSpace(answer) || (answer != "y" && answer != "n"))
            {
                Console.WriteLine("Invalid option. Try again.");
                continue;
            }
            break;
        }
        if (answer == "y")
        {
            library.RemoveLoan(loanId);
            Console.WriteLine("Book returned successfully.");
            return;
        }
        else
        {
            Console.WriteLine("Operation cancelled.");
            return;
        }
    }
    public void ReaderManage()
    {
        while (true)
        {
            Console.WriteLine("===========================");
            Console.WriteLine("     READER MANAGEMENT     ");
            Console.WriteLine("===========================");
            Console.WriteLine("1- Register new reader");
            Console.WriteLine("2- Manage readers");
            Console.WriteLine("3- Go back to menu");
            Console.Write("Select an option: ");

            int option;
            while (!int.TryParse(Console.ReadLine(), out option) || option < 1 || option > 3)
            {
                Console.Write("Invalid option. Please select a valid option: ");
            }

            if (option == 1)
            {
                NewReader();
            }
            else if (option == 2)
            {
                library.ListReaders();
            }
            else if (option == 3)
            {
                return;
            }

            Console.WriteLine("\nPress any key to continue.");
            Console.ReadKey();
            Console.Clear();
        }
    }
    public void NewReader()
    {
        Console.WriteLine("=============================");
        Console.WriteLine("     REGISTER NEW READER     ");
        Console.WriteLine("=============================");
        string name;
        while (true)
        {
            Console.Write("Enter the name of the reader: ");
            name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Invalid name. Please try again.");
                continue;
            }
            break;
        }   
        int age;
        while (true)
        {
            Console.Write("Enter the age of the reader: ");
            if (!int.TryParse(Console.ReadLine(), out age) || age < 1 || age > 120)
            {
                Console.WriteLine("Invalid age. Please try again.");
                continue;
            }
            break;
        }

        Reader reader = new Reader(name, age);
        library.AddReader(reader);
        Console.WriteLine("Reader registered successfully.");
    }
}