namespace Splitwise.Domain.Entities;

public class Settlement
{
    public int PayerId { get; }
    public int ReceiverId { get; }
    public decimal Amount { get; }

    public Settlement(
        int payerId,
        int receiverId,
        decimal amount)
    {
        PayerId = payerId;
        ReceiverId = receiverId;
        Amount = amount;
    }
}