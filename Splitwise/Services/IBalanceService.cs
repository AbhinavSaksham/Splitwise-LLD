namespace Splitwise.Services;

public interface IBalanceService
{
    void AddBalance(
        int payerId,
        int participantId,
        decimal amount);

    void RemoveBalance(
        int payerId,
        int participantId,
        decimal amount);

    Dictionary<int, decimal> GetBalance(int userId);

    void SettleBalance(
        int payerId,
        int receiverId);
}