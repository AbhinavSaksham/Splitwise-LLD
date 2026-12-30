namespace Splitwise.Services;

public class IdGenerator : IIdGenerator
{
    private int _userId;
    private int _groupId = 100;
    private int _expenseId;

    public int NextUserId()
    {
        return Interlocked.Increment(ref _userId);
    }

    public int NextGroupId()
    {
        return Interlocked.Increment(ref _groupId);
    }

    public int NextExpenseId()
    {
        return Interlocked.Increment(ref _expenseId);
    }
}