namespace LibraryManagementEF.Exceptions;

public class BookNotFoundException : LibraryException
{
    public string Isbn { get; }
    public BookNotFoundException(string isbn)
        : base($"Book with ISBN '{isbn}' was not found.")
    {
        Isbn = isbn;
    }
}