using Splitwise.Domain.Entities;
using Splitwise.Domain.Enums;

namespace Splitwise.Strategies;

public class ExactSplitStrategy : ISplitStrategy
{
    public SplitType Type => SplitType.Exact;

    public IReadOnlyList<ExpenseSplit> CalculateSplits(
        decimal totalAmount,
        List<User> participants,
        Dictionary<int, decimal>? values)
    {
        if (participants.Count == 0)
            throw new ArgumentException(
                "At least one participant is required.");

        if (values == null)
            throw new ArgumentException(
                "Exact split amounts are required.");

        foreach (var user in participants)
        {
            if (!values.ContainsKey(user.Id))
            {
                throw new ArgumentException(
                    $"No amount provided for user {user.Id}.");
            }

            if (values[user.Id] < 0)
            {
                throw new ArgumentException(
                    "Split amount cannot be negative.");
            }
        }

        decimal totalSplitAmount =
            participants.Sum(user => values[user.Id]);

        if (totalSplitAmount != totalAmount)
        {
            throw new ArgumentException(
                $"Exact split amounts must equal the total expense. " +
                $"Expected: {totalAmount}, Actual: {totalSplitAmount}");
        }

        var splits = new List<ExpenseSplit>();

        foreach (var user in participants)
        {
            splits.Add(
                new ExpenseSplit(
                    user.Id,
                    values[user.Id]));
        }

        return splits;
    }
}