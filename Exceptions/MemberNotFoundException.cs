namespace LibraryManagementEF.Exceptions;

public class MemberNotFoundException : LibraryException
{
    public string MemberId { get; }
    public MemberNotFoundException(string memberId)
        : base($"Member with ID '{memberId}' was not found.")
    {
        MemberId = memberId;
    }
}