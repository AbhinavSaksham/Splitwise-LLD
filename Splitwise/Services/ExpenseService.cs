using Splitwise.Domain.Entities;
using Splitwise.Domain.Enums;
using Splitwise.Repositories;
using Splitwise.Strategies;

namespace Splitwise.Services;

public class ExpenseService : IExpenseService
{
    private readonly IExpenseRepository _expenseRepository;
    private readonly IGroupRepository _groupRepository;
    private readonly IUserRepository _userRepository;
    private readonly ISplitStrategyFactory _splitStrategyFactory;
    private readonly IBalanceService _balanceService;
    private readonly IIdGenerator _idGenerator;

    public ExpenseService(
        IExpenseRepository expenseRepository,
        IGroupRepository groupRepository,
        IUserRepository userRepository,
        ISplitStrategyFactory splitStrategyFactory,
        IBalanceService balanceService,
        IIdGenerator idGenerator)
    {
        _expenseRepository = expenseRepository;
        _groupRepository = groupRepository;
        _userRepository = userRepository;
        _splitStrategyFactory = splitStrategyFactory;
        _balanceService = balanceService;
        _idGenerator = idGenerator;
    }

    public Expense AddExpense(
        int groupId,
        int payerId,
        decimal amount,
        string description,
        SplitType splitType,
        List<int> participantIds,
        Dictionary<int, decimal>? splitValues = null)
    {
        ValidateExpense(
            groupId,
            payerId,
            amount,
            description,
            participantIds);

        // Convert participant IDs to User objects
        var participants = new List<User>();

        foreach (var participantId in participantIds)
        {
            var user = _userRepository.GetById(participantId);

            if (user == null)
            {
                throw new KeyNotFoundException(
                    $"User with ID {participantId} not found.");
            }

            participants.Add(user);
        }

        // Get appropriate split strategy
        var strategy =
            _splitStrategyFactory.GetStrategy(splitType);

        // Calculate expense splits
        var splits = strategy.CalculateSplits(
            amount,
            participants,
            splitValues);

        // Create expense
        var expense = new Expense(
            _idGenerator.NextExpenseId(),
            groupId,
            payerId,
            amount,
            description,
            splitType,
            splits.ToList());

        // Save expense
        _expenseRepository.Add(expense);

        // Update balances
        UpdateBalances(
            payerId,
            splits);

        return expense;
    }

    public Expense GetExpense(int expenseId)
    {
        var expense =
            _expenseRepository.GetById(expenseId);

        if (expense == null)
        {
            throw new KeyNotFoundException(
                $"Expense with ID {expenseId} not found.");
        }

        return expense;
    }

    public IReadOnlyCollection<Expense> GetGroupExpenses(
        int groupId)
    {
        var group =
            _groupRepository.GetById(groupId);

        if (group == null)
        {
            throw new KeyNotFoundException(
                $"Group with ID {groupId} not found.");
        }

        return _expenseRepository
            .GetByGroupId(groupId);
    }

    private void ValidateExpense(
        int groupId,
        int payerId,
        decimal amount,
        string description,
        List<int> participantIds)
    {
        var group =
            _groupRepository.GetById(groupId);

        if (group == null)
        {
            throw new KeyNotFoundException(
                $"Group with ID {groupId} not found.");
        }

        if (amount <= 0)
        {
            throw new ArgumentException(
                "Expense amount must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException(
                "Expense description cannot be empty.");
        }

        if (!group.HasMember(payerId))
        {
            throw new InvalidOperationException(
                "Payer must be a member of the group.");
        }

        if (participantIds == null ||
            participantIds.Count == 0)
        {
            throw new ArgumentException(
                "At least one participant is required.");
        }

        // Prevent duplicate participants
        if (participantIds.Distinct().Count() != participantIds.Count)
        {
            throw new ArgumentException(
                "Duplicate participants are not allowed.");
        }

        foreach (var participantId in participantIds)
        {
            if (!group.HasMember(participantId))
            {
                throw new InvalidOperationException(
                    $"User {participantId} is not a member of the group.");
            }
        }
    }

    private void UpdateBalances(
        int payerId,
        IReadOnlyList<ExpenseSplit> splits)
    {
        foreach (var split in splits)
        {
            // Payer does not owe themselves
            if (split.UserId == payerId)
                continue;

            _balanceService.AddBalance(
                payerId,
                split.UserId,
                split.Amount);
        }
    }
}