using Splitwise.Domain.Entities;
using Splitwise.Domain.Enums;

namespace Splitwise.Strategies;

public class PercentageSplitStrategy : ISplitStrategy
{
    public SplitType Type => SplitType.Percentage;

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
                "Percentage values are required.");

        foreach (var user in participants)
        {
            if (!values.ContainsKey(user.Id))
            {
                throw new ArgumentException(
                    $"No percentage provided for user {user.Id}.");
            }

            if (values[user.Id] < 0)
            {
                throw new ArgumentException(
                    "Percentage cannot be negative.");
            }
        }

        decimal totalPercentage =
            participants.Sum(user => values[user.Id]);

        if (totalPercentage != 100)
        {
            throw new ArgumentException(
                $"Percentage split must equal 100%. " +
                $"Actual: {totalPercentage}%");
        }

        var splits = new List<ExpenseSplit>();

        foreach (var user in participants)
        {
            decimal splitAmount = Math.Round(
                totalAmount * values[user.Id] / 100m,
                2,
                MidpointRounding.AwayFromZero);

            splits.Add(
                new ExpenseSplit(
                    user.Id,
                    splitAmount));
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