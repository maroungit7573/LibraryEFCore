namespace LibraryManagementEF.Models;

public class Member
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public DateTime JoinDate { get; set; }

    public virtual int BorrowLimit => 3; 

    public virtual decimal CalculateFine(int daysLate)
    {
        return Math.Max(0, daysLate) * 0.50m;
    }

    public List<BorrowRecord> BorrowRecords { get; set; } = new();
}