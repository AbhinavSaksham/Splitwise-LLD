using Splitwise.Domain.Entities;

namespace Splitwise.Services;

public class SettlementService : ISettlementService
{
    private readonly IBalanceService _balanceService;

    public SettlementService(
        IBalanceService balanceService)
    {
        _balanceService = balanceService;
    }

    public IReadOnlyList<Settlement> GetSettlements(
        IEnumerable<int> userIds)
    {
        var netBalances =
            CalculateNetBalances(userIds);

        var creditors =
            new List<(int UserId, decimal Amount)>();

        var debtors =
            new List<(int UserId, decimal Amount)>();

        foreach (var balance in netBalances)
        {
            if (balance.Value > 0)
            {
                creditors.Add(
                    (balance.Key, balance.Value));
            }
            else if (balance.Value < 0)
            {
                debtors.Add(
                    (balance.Key, -balance.Value));
            }
        }

        var settlements =
            new List<Settlement>();

        int debtorIndex = 0;
        int creditorIndex = 0;

        while (
            debtorIndex < debtors.Count &&
            creditorIndex < creditors.Count)
        {
            var debtor = debtors[debtorIndex];
            var creditor = creditors[creditorIndex];

            decimal amount =
                Math.Min(
                    debtor.Amount,
                    creditor.Amount);

            settlements.Add(
                new Settlement(
                    debtor.UserId,
                    creditor.UserId,
                    amount));

            debtor.Amount -= amount;
            creditor.Amount -= amount;

            debtors[debtorIndex] = debtor;
            creditors[creditorIndex] = creditor;

            if (debtor.Amount == 0)
                debtorIndex++;

            if (creditor.Amount == 0)
                creditorIndex++;
        }

        return settlements;
    }

    private Dictionary<int, decimal> CalculateNetBalances(
        IEnumerable<int> userIds)
    {
        var netBalances =
            new Dictionary<int, decimal>();

        foreach (var userId in userIds)
        {
            netBalances[userId] = 0;
        }

        foreach (var userId in userIds)
        {
            var balances =
                _balanceService.GetBalance(userId);

            foreach (var balance in balances)
            {
                var otherUserId = balance.Key;
                var amount = balance.Value;

                // userId owes otherUserId
                netBalances[userId] -= amount;

                if (!netBalances.ContainsKey(otherUserId))
                {
                    netBalances[otherUserId] = 0;
                }

                netBalances[otherUserId] += amount;
            }
        }

        return netBalances;
    }
}