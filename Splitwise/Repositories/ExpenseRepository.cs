using Splitwise.Domain.Entities;

namespace Splitwise.Repositories;

public class ExpenseRepository : IExpenseRepository
{
    private readonly Dictionary<int, Expense> _expenses = new();

    public Expense Add(Expense expense)
    {
        if (_expenses.ContainsKey(expense.Id))
        {
            throw new InvalidOperationException(
                $"Expense with ID {expense.Id} already exists.");
        }

        _expenses[expense.Id] = expense;

        return expense;
    }

    public Expense? GetById(int id)
    {
        _expenses.TryGetValue(id, out var expense);

        return expense;
    }

    public IReadOnlyCollection<Expense> GetByGroupId(int groupId)
    {
        return _expenses.Values
            .Where(x => x.GroupId == groupId)
            .ToList();
    }

    public IReadOnlyCollection<Expense> GetAll()
    {
        return _expenses.Values.ToList();
    }
}