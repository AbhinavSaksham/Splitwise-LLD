using Splitwise.Domain.Entities;

namespace Splitwise.Services;

public interface ISettlementService
{
    IReadOnlyList<Settlement> GetSettlements(
        IEnumerable<int> userIds);
}