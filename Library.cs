public class Library
{
    private List<Book> books = new();

    public void AddBook(Book book)
    {
        books.Add(book);
    }
}