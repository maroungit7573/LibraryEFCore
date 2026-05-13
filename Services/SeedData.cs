using Microsoft.EntityFrameworkCore;
using LibraryManagementEF.Data;
using LibraryManagementEF.Models;

namespace LibraryManagementEF.Services;

public static class SeedData
{
    public static async Task PopulateAsync(LibraryDbContext db)
    {
        
        if (await db.Books.AnyAsync())
            return;

        // 10 books
        var hobbit       = new Book { Title = "The Hobbit",                Author = "J.R.R. Tolkien",      Isbn = "978-0345339683", Genre = "Fantasy",     PublicationYear = 1937 };
        var lotr         = new Book { Title = "The Lord of the Rings",     Author = "J.R.R. Tolkien",      Isbn = "978-0544003415", Genre = "Fantasy",     PublicationYear = 1954 };
        var cleanCode    = new Book { Title = "Clean Code",                Author = "Robert C. Martin",    Isbn = "978-0132350884", Genre = "Programming", PublicationYear = 2008 };
        var pragmatic    = new Book { Title = "The Pragmatic Programmer",  Author = "Andrew Hunt",         Isbn = "978-0201616224", Genre = "Programming", PublicationYear = 1999 };
        var nineteen84   = new Book { Title = "1984",                      Author = "George Orwell",       Isbn = "978-0451524935", Genre = "Fiction",     PublicationYear = 1949 };
        var pride        = new Book { Title = "Pride and Prejudice",       Author = "Jane Austen",         Isbn = "978-0141439518", Genre = "Fiction",     PublicationYear = 1813 };
        var sapiens      = new Book { Title = "Sapiens",                   Author = "Yuval Noah Harari",   Isbn = "978-0062316097", Genre = "History",     PublicationYear = 2014 };
        var briefHistory = new Book { Title = "A Brief History of Time",   Author = "Stephen Hawking",     Isbn = "978-0553380163", Genre = "Science",     PublicationYear = 1988 };
        var selfishGene  = new Book { Title = "The Selfish Gene",          Author = "Richard Dawkins",     Isbn = "978-0198788607", Genre = "Science",     PublicationYear = 1976 };
        var atomic       = new Book { Title = "Atomic Habits",             Author = "James Clear",         Isbn = "978-0735211292", Genre = "Self-Help",   PublicationYear = 2018 };

        db.Books.AddRange(hobbit, lotr, cleanCode, pragmatic, nineteen84, pride, sapiens, briefHistory, selfishGene, atomic);

        // 5 members — one premium
        var sarah = new Member        { FullName = "Sarah Khalil",    Email = "sarah@gmail.com", Phone = "0791234567", JoinDate = DateTime.UtcNow.AddYears(-2) };
        var ali   = new Member        { FullName = "Ali Hasan",       Email = "ali@gmail.com",   Phone = "0796543210", JoinDate = DateTime.UtcNow.AddYears(-1) };
        var lina  = new Member        { FullName = "Lina Ahmad",      Email = "lina@gmail.com",  Phone = "0791112222", JoinDate = DateTime.UtcNow.AddMonths(-6) };
        var omar  = new Member        { FullName = "Omar Said",       Email = "omar@gmail.com",  Phone = "0793334444", JoinDate = DateTime.UtcNow.AddMonths(-3) };
        var reem  = new PremiumMember { FullName = "Reem Al-Khoury",  Email = "reem@gmail.com",  Phone = "0795556666", JoinDate = DateTime.UtcNow.AddMonths(-1) };

        db.Members.AddRange(sarah, ali, lina, omar, reem);

        // Save now so IDs get assigned
        await db.SaveChangesAsync();

        // Borrow records
        var now = DateTime.UtcNow;

        // Sarah took The Hobbit 20 days ago — 6 days overdue
        hobbit.IsAvailable = false;
        db.BorrowRecords.Add(new BorrowRecord
        {
            BookId = hobbit.Id, MemberId = sarah.Id,
            BorrowedAt = now.AddDays(-20), DueDate = now.AddDays(-6)
        });

        // Ali currently has Clean Code (recent)
        cleanCode.IsAvailable = false;
        db.BorrowRecords.Add(new BorrowRecord
        {
            BookId = cleanCode.Id, MemberId = ali.Id,
            BorrowedAt = now.AddDays(-3), DueDate = now.AddDays(11)
        });

        // Ali previously borrowed and returned Pragmatic Programmer
        db.BorrowRecords.Add(new BorrowRecord
        {
            BookId = pragmatic.Id, MemberId = ali.Id,
            BorrowedAt = now.AddDays(-30), DueDate = now.AddDays(-16),
            ReturnedAt = now.AddDays(-15)
        });

        // Reem (premium) currently has Pride and Prejudice
        pride.IsAvailable = false;
        db.BorrowRecords.Add(new BorrowRecord
        {
            BookId = pride.Id, MemberId = reem.Id,
            BorrowedAt = now.AddDays(-1), DueDate = now.AddDays(13)
        });

        // Lina previously borrowed and returned Sapiens
        db.BorrowRecords.Add(new BorrowRecord
        {
            BookId = sapiens.Id, MemberId = lina.Id,
            BorrowedAt = now.AddDays(-25), DueDate = now.AddDays(-11),
            ReturnedAt = now.AddDays(-12)
        });

        await db.SaveChangesAsync();
    }
}