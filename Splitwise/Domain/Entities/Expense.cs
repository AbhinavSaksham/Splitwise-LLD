using Splitwise.Domain.Enums;

namespace Splitwise.Domain.Entities;

public class Expense
{
    private readonly List<ExpenseSplit> _splits;

    public int Id { get; }
    public int GroupId { get; }
    public int PayerId { get; private set; }
    public decimal Amount { get; private set; }
    public string Description { get; private set; }
    public SplitType SplitType { get; private set; }

    public IReadOnlyCollection<ExpenseSplit> Splits => _splits;

    public Expense(
        int id,
        int groupId,
        int payerId,
        decimal amount,
        string description,
        SplitType splitType,
        IEnumerable<ExpenseSplit> splits)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid expense ID.");

        if (groupId <= 0)
            throw new ArgumentException("Invalid group ID.");

        if (payerId <= 0)
            throw new ArgumentException("Invalid payer ID.");

        if (amount <= 0)
            throw new ArgumentException(
                "Expense amount must be greater than zero.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException(
                "Expense description cannot be empty.");

        if (splits == null)
            throw new ArgumentNullException(nameof(splits));

        Id = id;
        GroupId = groupId;
        PayerId = payerId;
        Amount = amount;
        Description = description;
        SplitType = splitType;

        _splits = splits.ToList();

        ValidateSplits();
    }

    private void ValidateSplits()
    {
        if (_splits.Count == 0)
            throw new ArgumentException(
                "Expense must have at least one split.");

        var totalSplit = _splits.Sum(x => x.Amount);

        if (totalSplit != Amount)
        {
            throw new ArgumentException(
                "Total split amount must equal expense amount.");
        }
    }

    public void Modify( // user can only modify their expense, not others.
        decimal amount,
        string description,
        SplitType splitType,
        IEnumerable<ExpenseSplit> splits)
    {
        if (amount <= 0)
            throw new ArgumentException(
                "Expense amount must be greater than zero.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException(
                "Expense description cannot be empty.");

        var newSplits = splits?.ToList()
            ?? throw new ArgumentNullException(nameof(splits));

        var totalSplit = newSplits.Sum(x => x.Amount);

        if (totalSplit != amount)
        {
            throw new ArgumentException(
                "Total split amount must equal expense amount.");
        }

        Amount = amount;
        Description = description;
        SplitType = splitType;

        _splits.Clear();
        _splits.AddRange(newSplits);
    }
}