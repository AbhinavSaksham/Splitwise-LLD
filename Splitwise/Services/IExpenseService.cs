using Splitwise.Domain.Entities;
using Splitwise.Domain.Enums;

namespace Splitwise.Services;

public interface IExpenseService
{
    Expense AddExpense(
        int groupId,
        int payerId,
        decimal amount,
        string description,
        SplitType splitType,
        List<int> participantIds,
        Dictionary<int, decimal>? splitValues = null);

    Expense GetExpense(int expenseId);

    IReadOnlyCollection<Expense> GetGroupExpenses(
        int groupId);
}