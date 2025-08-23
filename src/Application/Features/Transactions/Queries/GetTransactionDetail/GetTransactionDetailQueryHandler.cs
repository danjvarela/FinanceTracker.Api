using Application.Abstractions.Persistence;
using Application.Exceptions;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Transactions.Queries.GetTransactionDetail;

public class GetTransactionDetailQueryHandler(IMapper mapper, IAsyncRepository<Transaction> transactionRepository) : IRequestHandler<GetTransactionDetailQuery, GetTransactionDetailQueryResponse>
{
    private readonly IMapper _mapper = mapper;
    private readonly IAsyncRepository<Transaction> _transactionRepository = transactionRepository;

    public async Task<GetTransactionDetailQueryResponse> Handle(GetTransactionDetailQuery request, CancellationToken cancellationToken)
    {
        var transaction = await _transactionRepository.GetByIdAsync(request.Id);

        if (transaction == null)
        {
            throw new NotFoundException(nameof(transaction), request.Id);
        }

        var dto = _mapper.Map<TransactionDetailDto>(transaction);
        return new GetTransactionDetailQueryResponse() { Data = dto };
    }
}
