using Microsoft.EntityFrameworkCore;
using LibraryManagementEF.Data;
using LibraryManagementEF.Exceptions;
using LibraryManagementEF.Models;

namespace LibraryManagementEF.Services;

public class LibraryService
{
    private readonly LibraryDbContext _db;

    private const int LoanPeriodDays = 14;

    public LibraryService(LibraryDbContext db)
    {
        _db = db;
    }

    // ---------- Add / Register ----------

    public async Task AddBookAsync(Book book)
    {
        if (await _db.Books.AnyAsync(b => b.Isbn == book.Isbn))
            throw new InvalidOperationException($"A book with ISBN {book.Isbn} already exists.");

        _db.Books.Add(book);
        await _db.SaveChangesAsync();
    }

    public async Task RegisterMemberAsync(Member member)
    {
        _db.Members.Add(member);
        await _db.SaveChangesAsync();
    }

    // ---------- Borrow / Return ----------

    public async Task BorrowBookAsync(int memberId, string isbn)
    {
        var book = await _db.Books.FirstOrDefaultAsync(b => b.Isbn == isbn)
            ?? throw new BookNotFoundException(isbn);

        var member = await _db.Members.FindAsync(memberId)
            ?? throw new MemberNotFoundException(memberId.ToString());

        if (!book.IsAvailable)
            throw new BookNotAvailableException(book.Isbn, book.Title);

        int currentBorrowCount = await _db.BorrowRecords
            .CountAsync(br => br.MemberId == memberId && br.ReturnedAt == null);

        if (currentBorrowCount >= member.BorrowLimit)
            throw new MemberLimitReachedException(memberId.ToString(), member.FullName, member.BorrowLimit);

        book.IsAvailable = false;

        _db.BorrowRecords.Add(new BorrowRecord
        {
            BookId = book.Id,
            MemberId = member.Id,
            BorrowedAt = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(LoanPeriodDays)
        });

        await _db.SaveChangesAsync();
    }

    public async Task<decimal> ReturnBookAsync(int memberId, string isbn)
    {
        var book = await _db.Books.FirstOrDefaultAsync(b => b.Isbn == isbn)
            ?? throw new BookNotFoundException(isbn);

        var member = await _db.Members.FindAsync(memberId)
            ?? throw new MemberNotFoundException(memberId.ToString());

        var activeBorrow = await _db.BorrowRecords
            .FirstOrDefaultAsync(br => br.BookId == book.Id
                                    && br.MemberId == memberId
                                    && br.ReturnedAt == null)
            ?? throw new BookNotBorrowedException(book.Isbn, member.FullName);

        int daysLate = (int)(DateTime.UtcNow - activeBorrow.DueDate).TotalDays;
        decimal fine = member.CalculateFine(daysLate);

        activeBorrow.ReturnedAt = DateTime.UtcNow;
        activeBorrow.FineCharged = fine;
        book.IsAvailable = true;

        await _db.SaveChangesAsync();

        return fine;
    }

    // ---------- Queries ----------

    public async Task<List<Book>> GetAllBooksAsync()
    {
        return await _db.Books
            .OrderBy(b => b.Title)
            .ToListAsync();
    }

    public async Task<List<Member>> GetAllMembersAsync()
    {
        return await _db.Members
            .OrderBy(m => m.FullName)
            .ToListAsync();
    }

    public async Task<List<Book>> SearchAsync(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return new List<Book>();

        string lower = keyword.ToLower();
        return await _db.Books
            .Where(b => b.Title.ToLower().Contains(lower)
                     || b.Author.ToLower().Contains(lower)
                     || b.Genre.ToLower().Contains(lower))
            .ToListAsync();
    }

    public async Task<List<OverdueRecord>> GetOverdueAsync()
    {
        var now = DateTime.UtcNow;
        return await _db.BorrowRecords
            .Where(br => br.ReturnedAt == null && br.DueDate < now)
            .Select(br => new OverdueRecord(
                br.Book.Title,
                br.Book.Isbn,
                br.Member.FullName,
                br.Member.Email,
                br.Member.Phone,
                br.DueDate,
                (int)(now - br.DueDate).TotalDays))
            .ToListAsync();
    }

    public async Task<List<GenrePopularity>> GetTopGenresAsync(int count = 3)
    {
        var grouped = await _db.BorrowRecords
            .GroupBy(br => br.Book.Genre)
            .Select(g => new { Genre = g.Key, BorrowCount = g.Count() })
            .OrderByDescending(g => g.BorrowCount)
            .Take(count)
            .ToListAsync();

        return grouped
            .Select(g => new GenrePopularity(g.Genre, g.BorrowCount))
            .ToList();
    }
}