using Domain.Enums;
using MediatR;

namespace Application.Features.Transactions.Commands.UpdateTransaction;

public class UpdateTransactionCommand : IRequest
{
    public Guid Id { get; set; }

    public string Description { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public DateTime Date { get; set; }

    public TransactionType Type { get; set; }

    public Guid CategoryId { get; set; }

    public Guid AccountId { get; set; }
}