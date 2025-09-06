using Domain.Enums;

namespace Application.Features.Transactions.Commands.UpdateTransaction;

public class UpdateTransactionDto
{
    public string Description { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public DateTime Date { get; set; }

    public TransactionType Type { get; set; }

    public int CategoryId { get; set; }

    public int AccountId { get; set; }
}