public class Loan
{
    private static int NextId = 1;
    public int LoanId { get; private set; }
    public Book Book { get; private set; }
    public Reader Reader { get; private set; }
    public DateTime LoanDate { get; private set; }
    public DateTime? ReturnDate { get; private set; }

    public Loan(Book book, Reader reader)
    {
        this.Book = book;
        this.Reader = reader;
        this.LoanDate = DateTime.Now;
        this.ReturnDate = null;
        this.LoanId = NextId++; 
    }
}