namespace Splitwise.Domain.Entities;

public class ExpenseSplit
{
    public int UserId { get; }
    public decimal Amount { get; } //we use decimal for money instead of double
                                   //-> avoid many floating point, provide appropiate base

    public ExpenseSplit(int userId, decimal amount)
    {
        if (userId <= 0)
            throw new ArgumentException("Invalid user ID.");

        if (amount < 0)
            throw new ArgumentException("Split amount cannot be negative.");

        UserId = userId;
        Amount = amount;
    }
}