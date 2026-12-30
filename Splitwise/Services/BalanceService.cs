namespace Splitwise.Services;

public class BalanceService : IBalanceService
{
    // Key = person who owes money
    // Value = people they owe and the amount
    private readonly Dictionary<int, Dictionary<int, decimal>> _balances
        = new();

    public void AddBalance(
        int payerId,
        int participantId,
        decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException(
                "Balance amount must be greater than zero.");

        if (payerId == participantId)
            return;

        // participant owes payer
        AddOrUpdateBalance(
            participantId,
            payerId,
            amount);
    }

    public void RemoveBalance(
        int payerId,
        int participantId,
        decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException(
                "Balance amount must be greater than zero.");

        if (payerId == participantId)
            return;

        // participant's debt towards payer is reduced
        AddOrUpdateBalance(
            participantId,
            payerId,
            -amount);
    }

    public Dictionary<int, decimal> GetBalance(int userId)
    {
        if (!_balances.TryGetValue(
                userId,
                out var balances))
        {
            return new Dictionary<int, decimal>();
        }

        return new Dictionary<int, decimal>(balances);
    }

    public void SettleBalance(
        int payerId,
        int receiverId)
    {
        if (payerId == receiverId)
        {
            throw new ArgumentException(
                "Payer and receiver cannot be the same user.");
        }

        // payerId owes receiverId
        if (!_balances.TryGetValue(
                payerId,
                out var balances) ||
            !balances.TryGetValue(
                receiverId,
                out var amount) ||
            amount <= 0)
        {
            throw new InvalidOperationException(
                $"User {payerId} does not owe User {receiverId}.");
        }

        balances.Remove(receiverId);
    }

    private void AddOrUpdateBalance(
        int userId,
        int otherUserId,
        decimal amount)
    {
        if (!_balances.ContainsKey(userId))
        {
            _balances[userId] =
                new Dictionary<int, decimal>();
        }

        if (!_balances[userId].ContainsKey(otherUserId))
        {
            _balances[userId][otherUserId] = 0;
        }

        _balances[userId][otherUserId] += amount;

        if (_balances[userId][otherUserId] <= 0)
        {
            _balances[userId].Remove(otherUserId);
        }
    }
}