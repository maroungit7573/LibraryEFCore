namespace LibraryManagementEF.Exceptions;

public class BookNotAvailableException : LibraryException
{
    public string Isbn { get; }
    public string Title { get; }
    public BookNotAvailableException(string isbn, string title)
        : base($"Book '{title}' (ISBN: {isbn}) is not available for borrowing.")
    {
        Isbn = isbn;
        Title = title;
    }
}