using MediatR;

namespace Application.Features.Transactions.Commands.DeleteTransaction;

public class DeleteTransactionCommand : IRequest
{
    public int Id { get; set; }
}