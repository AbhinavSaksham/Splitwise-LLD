using Splitwise.Domain.Entities;
using Splitwise.Domain.Enums;

namespace Splitwise.Strategies;

public interface ISplitStrategy
{
    SplitType Type { get; }

    IReadOnlyList<ExpenseSplit> CalculateSplits(
        decimal totalAmount,
        List<User> participants,
        Dictionary<int, decimal>? values);
}