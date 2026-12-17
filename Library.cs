public class Library
{
    private List<Book> books = new();
    private List<Reader> readers = new();
    private List<Loan> loans = new();

    public void AddBook(Book book)
    {
        books.Add(book);
    }
    public void ListBooks()
    {
        if (books.Count == 0)
        {
            Console.WriteLine("There is no registered books.");
        }
        else 
        {
            Console.WriteLine("==========================");
            Console.WriteLine("     REGISTERED BOOKS     ");
            Console.WriteLine("==========================");
            foreach (Book book in books)
            {
                Console.WriteLine("---------------------------------");
                Console.WriteLine($"Name: {book.BookName}");
                Console.WriteLine($"Id: {book.BookId}");
                Console.WriteLine($"Author: {book.BookAuthor}");
                Console.WriteLine($"Year: {book.BookYear}");
                Console.WriteLine($"Is available? {book.IsAvailable}");
            }
        }
    }

    public void AddReader(Reader reader)
    {
        readers.Add(reader);
    }
    public void ListReaders()
    {
        if (readers.Count == 0)
        {
            Console.WriteLine("There is no registered readers.");
        }
        else
        {
            Console.WriteLine("============================");
            Console.WriteLine("     REGISTERED READERS     ");
            Console.WriteLine("============================");
            foreach (Reader reader in readers)
            {
                Console.WriteLine("---------------------------------");
                Console.WriteLine($"Name: {reader.ReaderName}");
                Console.WriteLine($"Age: {reader.ReaderAge}");
                Console.WriteLine($"Id: {reader.ReaderId}");
                Console.WriteLine("---------------------------------");
            }
        }
    }
    public Book? FindBookById(int id)
    {
        foreach (Book book in books)
        {
            if (id == book.BookId)
            {
                return book;
            }
        }
        
        return null;
    }
    public bool AddLoan(Book book, Reader reader)
    {
        ArgumentNullException.ThrowIfNull(book);
        ArgumentNullException.ThrowIfNull(reader);
        if (!book.IsAvailable)
        {
            Console.WriteLine("Book is not available.");
            return false;
        }

        Loan loan = new Loan(book, reader);
        loans.Add(loan);
        book.LoanBook();
        return true;
    }
    public Reader? FindReaderById(int id)
    {
        foreach (Reader reader in readers)
        {
            if (id == reader.ReaderId)
            {
                return reader;
            }
        }
        
        return null;
    }
}