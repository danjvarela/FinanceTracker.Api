using Application.Abstractions.Persistence;
using Application.Exceptions;
using AutoMapper;
using MediatR;

namespace Application.Features.Transactions.Queries.GetTransactionDetail;

public class GetTransactionDetailQueryHandler(IMapper mapper, ITransactionRepository transactionRepository)
    : IRequestHandler<GetTransactionDetailQuery, GetTransactionDetailQueryResponse>
{
    private readonly IMapper _mapper = mapper;
    private readonly ITransactionRepository _transactionRepository = transactionRepository;

    public async Task<GetTransactionDetailQueryResponse> Handle(GetTransactionDetailQuery request,
        CancellationToken cancellationToken)
    {
        var transaction = await _transactionRepository.GetByIdAsync(request.Id);

        if (transaction == null) throw new NotFoundException(nameof(transaction), request.Id);

        return new GetTransactionDetailQueryResponse
        {
            Data = _mapper.Map<TransactionDto>(transaction)
        };
    }
}