namespace LibraryManagementEF.Exceptions;

public abstract class LibraryException : Exception
{
    protected LibraryException(string message) : base(message) { }
}