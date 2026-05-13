namespace LibraryManagementEF.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string Isbn { get; set; } = "";
    public string Genre { get; set; } = "";
    public int PublicationYear { get; set; }
    public bool IsAvailable { get; set; } = true;

    // Navigation property: all the times this book has been borrowed 
    // This is the C# way to express a foreign-key relationship.
    public List<BorrowRecord> BorrowRecords { get; set; } = new();
}