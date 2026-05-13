using LibraryManagementEF.Exceptions;
using LibraryManagementEF.Models;
using LibraryManagementEF.Services;

namespace LibraryManagementEF.UI;

public class ConsoleApp
{
    private readonly LibraryService _library;

    public ConsoleApp(LibraryService library)
    {
        _library = library;
    }

    public async Task RunAsync()
    {
        while (true)
        {
            ShowMenu();
            string? choice = Console.ReadLine();

            if (choice == "0")
            {
                Console.WriteLine("Goodbye!");
                return;
            }

            try
            {
                await DispatchAsync(choice);
            }
            catch (LibraryException ex)
            {
                Console.WriteLine($"Library error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }

            Console.WriteLine();
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }
    }

    private void ShowMenu()
    {
        Console.Clear();
        Console.WriteLine("=== BookHaven Library (PostgreSQL/EF Core) ===");
        Console.WriteLine("1. Add a new book");
        Console.WriteLine("2. Register a new member");
        Console.WriteLine("3. Borrow a book");
        Console.WriteLine("4. Return a book");
        Console.WriteLine("5. Search books");
        Console.WriteLine("6. List all books");
        Console.WriteLine("7. List all members");
        Console.WriteLine("8. Overdue books report");
        Console.WriteLine("9. Top 3 popular genres");
        Console.WriteLine("0. Exit");
        Console.Write("Choose an option: ");
    }

    private async Task DispatchAsync(string? choice)
    {
        switch (choice)
        {
            case "1": await AddBookAsync(); break;
            case "2": await RegisterMemberAsync(); break;
            case "3": await BorrowBookAsync(); break;
            case "4": await ReturnBookAsync(); break;
            case "5": await SearchBooksAsync(); break;
            case "6": await ListBooksAsync(); break;
            case "7": await ListMembersAsync(); break;
            case "8": await ShowOverdueAsync(); break;
            case "9": await ShowTopGenresAsync(); break;
            default:  Console.WriteLine("Invalid option."); break;
        }
    }

    private async Task AddBookAsync()
    {
        Console.Write("Title: ");
        string? title = Console.ReadLine();
        Console.Write("Author: ");
        string? author = Console.ReadLine();
        Console.Write("ISBN: ");
        string? isbn = Console.ReadLine();
        Console.Write("Genre: ");
        string? genre = Console.ReadLine();
        Console.Write("Publication year: ");
        if (!int.TryParse(Console.ReadLine(), out int year))
        {
            Console.WriteLine("Invalid year.");
            return;
        }

        await _library.AddBookAsync(new Book
        {
            Title = title ?? "",
            Author = author ?? "",
            Isbn = isbn ?? "",
            Genre = genre ?? "",
            PublicationYear = year
        });
        Console.WriteLine("Book added successfully.");
    }

    private async Task RegisterMemberAsync()
    {
        Console.Write("Full name: ");
        string? fullName = Console.ReadLine();
        Console.Write("Email: ");
        string? email = Console.ReadLine();
        Console.Write("Phone: ");
        string? phone = Console.ReadLine();
        Console.Write("Premium member? (y/n): ");
        bool premium = (Console.ReadLine() ?? "").Trim().Equals("y", StringComparison.OrdinalIgnoreCase);

        Member member = premium
            ? new PremiumMember { FullName = fullName ?? "", Email = email ?? "", Phone = phone ?? "", JoinDate = DateTime.UtcNow }
            : new Member        { FullName = fullName ?? "", Email = email ?? "", Phone = phone ?? "", JoinDate = DateTime.UtcNow };

        await _library.RegisterMemberAsync(member);
        Console.WriteLine($"Member registered with ID {member.Id}.");
    }

    private async Task BorrowBookAsync()
    {
        Console.Write("Member ID: ");
        if (!int.TryParse(Console.ReadLine(), out int memberId))
        {
            Console.WriteLine("Invalid member ID.");
            return;
        }
        Console.Write("Book ISBN: ");
        string? isbn = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(isbn))
        {
            Console.WriteLine("ISBN cannot be empty.");
            return;
        }

        await _library.BorrowBookAsync(memberId, isbn);
        Console.WriteLine("Book borrowed successfully.");
    }

    private async Task ReturnBookAsync()
    {
        Console.Write("Member ID: ");
        if (!int.TryParse(Console.ReadLine(), out int memberId))
        {
            Console.WriteLine("Invalid member ID.");
            return;
        }
        Console.Write("Book ISBN: ");
        string? isbn = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(isbn))
        {
            Console.WriteLine("ISBN cannot be empty.");
            return;
        }

        decimal fine = await _library.ReturnBookAsync(memberId, isbn);
        Console.WriteLine($"Book returned. Fine: {fine:F2} JD");
    }

    private async Task SearchBooksAsync()
    {
        Console.Write("Search keyword: ");
        string? keyword = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(keyword))
        {
            Console.WriteLine("Keyword cannot be empty.");
            return;
        }

        var results = await _library.SearchAsync(keyword);
        if (results.Count == 0)
        {
            Console.WriteLine("No books found matching that keyword.");
            return;
        }

        Console.WriteLine($"Found {results.Count} book(s):");
        foreach (var b in results)
            Console.WriteLine($"  {FormatBook(b)}");
    }

    private async Task ListBooksAsync()
    {
        var books = await _library.GetAllBooksAsync();
        Console.WriteLine($"Total books: {books.Count}");
        foreach (var b in books)
            Console.WriteLine($"  {FormatBook(b)}");
    }

    private async Task ListMembersAsync()
    {
        var members = await _library.GetAllMembersAsync();
        Console.WriteLine($"Total members: {members.Count}");
        foreach (var m in members)
            Console.WriteLine($"  {FormatMember(m)}");
    }

    private async Task ShowOverdueAsync()
    {
        var overdue = await _library.GetOverdueAsync();
        if (overdue.Count == 0)
        {
            Console.WriteLine("No overdue books.");
            return;
        }

        Console.WriteLine($"Overdue books: {overdue.Count}");
        foreach (var rec in overdue)
        {
            Console.WriteLine($"  '{rec.Title}' (ISBN {rec.Isbn})");
            Console.WriteLine($"    Borrower: {rec.MemberName} ({rec.MemberEmail}, {rec.MemberPhone})");
            Console.WriteLine($"    Due: {rec.DueDate:yyyy-MM-dd} — {rec.DaysOverdue} days overdue");
        }
    }

    private async Task ShowTopGenresAsync()
    {
        var topGenres = await _library.GetTopGenresAsync();
        if (topGenres.Count == 0)
        {
            Console.WriteLine("No borrowing history yet.");
            return;
        }

        Console.WriteLine("Top Genres:");
        foreach (var g in topGenres)
            Console.WriteLine($"  {g.Genre}: {g.BorrowCount} borrow(s)");
    }

    private static string FormatBook(Book b)
    {
        string status = b.IsAvailable ? "Available" : "Borrowed";
        return $"[{b.Id}] \"{b.Title}\" by {b.Author} ({b.PublicationYear}) [{b.Genre}] - ISBN: {b.Isbn} - {status}";
    }

    private static string FormatMember(Member m)
    {
        string type = m is PremiumMember ? "Premium" : "Regular";
        return $"[{m.Id}] {type}: {m.FullName} ({m.Email}, {m.Phone}) - Joined: {m.JoinDate:yyyy-MM-dd}";
    }
}