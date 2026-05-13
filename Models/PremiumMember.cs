namespace LibraryManagementEF.Models;

public class PremiumMember : Member
{
    public override int BorrowLimit => 5;

    public override decimal CalculateFine(int daysLate)
    {
        int chargeable = Math.Max(0, daysLate - 3);
        return chargeable * 0.50m;
    }
}