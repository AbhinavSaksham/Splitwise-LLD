using Splitwise.Domain.Enums;

namespace Splitwise.Strategies;

public class SplitStrategyFactory : ISplitStrategyFactory
{
    private readonly IEnumerable<ISplitStrategy> _strategies;

    public SplitStrategyFactory(IEnumerable<ISplitStrategy> strategies)
    {
        _strategies = strategies;
    }

    public ISplitStrategy GetStrategy(SplitType splitType)
    {
        var strategy = _strategies
            .FirstOrDefault(x => x.Type == splitType);

        if (strategy == null)
        {
            throw new ArgumentException(
                $"No split strategy found for type: {splitType}");
        }

        return strategy;
    }
}