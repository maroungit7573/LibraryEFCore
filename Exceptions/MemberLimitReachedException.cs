namespace LibraryManagementEF.Exceptions;

public class MemberLimitReachedException : LibraryException
{
    public string MemberId { get; }
    public string MemberName { get; }
    public int Limit { get; }
    public MemberLimitReachedException(string memberId, string memberName, int limit)
        : base($"Member {memberName} (ID: {memberId}) has reached the borrow limit of {limit}.")
    {
        MemberId = memberId;
        MemberName = memberName;
        Limit = limit;
    }
}