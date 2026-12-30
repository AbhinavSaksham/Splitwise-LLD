namespace Splitwise.Services;

public interface IIdGenerator
{
    int NextUserId();
    int NextGroupId();
    int NextExpenseId();
}