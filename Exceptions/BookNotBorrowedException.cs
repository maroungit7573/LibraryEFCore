namespace LibraryManagementEF.Exceptions;

public class BookNotBorrowedException : LibraryException
{
    public string Isbn { get; }
    public string MemberName { get; }
    public BookNotBorrowedException(string isbn, string memberName)
        : base($"Member {memberName} has not borrowed book with ISBN {isbn}.")
    {
        Isbn = isbn;
        MemberName = memberName;
    }
}