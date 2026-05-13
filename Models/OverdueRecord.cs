namespace LibraryManagementEF.Models;

public record OverdueRecord(
    string Title,
    string Isbn,
    string MemberName,
    string MemberEmail,
    string MemberPhone,
    DateTime DueDate,
    int DaysOverdue);