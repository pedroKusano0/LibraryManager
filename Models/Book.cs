public class Book
{
    private static int nextId = 1;

    public string BookName { get; private set; }
    public string BookAuthor { get; private set;}
    public int BookYear { get; private set; }
    public bool IsAvailable { get; private set; } = true;
    public int BookId { get; private set; }

    public Book(string name, string author, int year)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Invalid name.", nameof(name));
        }
        if (string.IsNullOrWhiteSpace(author))
        {
            throw  new ArgumentException("Invalid author.", nameof(author));
        }
        if (year < 1 || year > 2027)
        {
            throw new ArgumentOutOfRangeException(nameof(year), "Invalid year.");
        }
        
        this.BookName = name;
        this.BookAuthor = author;
        this.BookYear = year;
        this.BookId = nextId++;
    }
    public void LoanBook()
    {
        IsAvailable = false;
    }
    public void ReturnBook()
    {
        IsAvailable = true;
    }
}   