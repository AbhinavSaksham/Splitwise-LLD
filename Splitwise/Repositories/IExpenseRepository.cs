using Splitwise.Domain.Entities;

namespace Splitwise.Repositories;

public interface IExpenseRepository
{
    Expense Add(Expense expense);

    Expense? GetById(int id);

    IReadOnlyCollection<Expense> GetByGroupId(int groupId);

    IReadOnlyCollection<Expense> GetAll();
}