using Splitwise.Domain.Enums;

namespace Splitwise.Strategies;

public interface ISplitStrategyFactory
{
    ISplitStrategy GetStrategy(SplitType splitType);
}