using Microsoft.EntityFrameworkCore;
using LibraryManagementEF.Models;

namespace LibraryManagementEF.Data;

public class LibraryDbContext : DbContext
{
    public DbSet<Book> Books { get; set; } = null!;
    public DbSet<Member> Members { get; set; } = null!;
    public DbSet<BorrowRecord> BorrowRecords { get; set; } = null!;

    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>()
            .HasIndex(b => b.Isbn)
            .IsUnique();

        modelBuilder.Entity<Member>()
            .HasDiscriminator<string>("member_type")
            .HasValue<Member>("regular")
            .HasValue<PremiumMember>("premium");

        modelBuilder.Entity<Member>()
            .Ignore(m => m.BorrowLimit);

        modelBuilder.Entity<BorrowRecord>()
            .HasOne(br => br.Book)
            .WithMany(b => b.BorrowRecords)
            .HasForeignKey(br => br.BookId);

        modelBuilder.Entity<BorrowRecord>()
            .HasOne(br => br.Member)
            .WithMany(m => m.BorrowRecords)
            .HasForeignKey(br => br.MemberId);
    }
}