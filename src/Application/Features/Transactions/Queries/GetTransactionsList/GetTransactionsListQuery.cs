using Domain.Enums;
using MediatR;

namespace Application.Features.Transactions.Queries.GetTransactionsList;

public class GetTransactionsListQuery : IRequest<GetTransactionsListQueryResponse>
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public int? AccountId { get; set; }
    public TransactionType? Type { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public string? SortColumn { get; set; }
    public string? SortOrder { get; set; }
    public int? Page { get; set; }
    public int? PageSize { get; set; }
}
