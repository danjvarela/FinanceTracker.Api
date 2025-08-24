using Application.Abstractions.Persistence;
using Application.Exceptions;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Accounts.Queries.GetAccountDetail;

public class GetAccountDetailQueryHandler(IMapper mapper, IAccountRepository accountRepository)
    : IRequestHandler<GetAccountDetailQuery, GetAccountDetailQueryResponse>
{
    private readonly IMapper _mapper = mapper;
    private readonly IAccountRepository _accountRepository = accountRepository;

    public async Task<GetAccountDetailQueryResponse> Handle(GetAccountDetailQuery request,
        CancellationToken cancellationToken)
    {
        var account = await _accountRepository.GetByIdAsync(request.Id);

        if (account == null) throw new NotFoundException(nameof(Account), request.Id);

        return new GetAccountDetailQueryResponse { Data = _mapper.Map<AccountDto>(account) };
    }
}