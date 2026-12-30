namespace Splitwise.Domain.Entities;

public class Group
{
    private readonly HashSet<int> _memberIds = new(); //we store hash rather than list + no duplicate
                                                      //coz group only needs to know which users are members
    //The UserRepository/UserService is responsible for retrieving the actual user.
    private readonly List<int> _expenseIds = new();

    public int Id { get; }
    public string Name { get; }

    public IReadOnlyCollection<int> MemberIds => _memberIds;
    public IReadOnlyCollection<int> ExpenseIds => _expenseIds;

    public Group(int id, string name)
    {
        if (id <= 0)
            throw new ArgumentException("Group ID must be greater than 0.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Group name cannot be empty.");

        Id = id;
        Name = name;
    }

    public void AddMember(int userId)
    {
        if (userId <= 0)
            throw new ArgumentException("Invalid user ID.");

        _memberIds.Add(userId);
    }

    public bool HasMember(int userId)
    {
        return _memberIds.Contains(userId);
    }

    public void AddExpense(int expenseId)
    {
        if (expenseId <= 0)
            throw new ArgumentException("Invalid expense ID.");

        _expenseIds.Add(expenseId);
    }
}