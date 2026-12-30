using Splitwise.Domain.Entities;
using Splitwise.Domain.Enums;

namespace Splitwise.Strategies;

public class EqualSplitStrategy : ISplitStrategy
{
    public SplitType Type => SplitType.Equal;

    public IReadOnlyList<ExpenseSplit> CalculateSplits(
        decimal totalAmount,
        List<User> participants,
        Dictionary<int, decimal>? values)
    {
        if (participants.Count == 0)
            throw new ArgumentException(
                "At least one participant is required.");

        decimal share = Math.Round(
            totalAmount / participants.Count,
            2,
            MidpointRounding.AwayFromZero);

        var splits = new List<ExpenseSplit>();

        foreach (var user in participants)
        {
            splits.Add(
                new ExpenseSplit(user.Id, share));
        }

        // Handle rounding difference
        decimal difference =
            totalAmount - splits.Sum(x => x.Amount);

        if (difference != 0)
        {
            var last = splits[^1];

            splits[^1] = new ExpenseSplit(
                last.UserId,
                last.Amount + difference);
        }

        return splits;
    }
}