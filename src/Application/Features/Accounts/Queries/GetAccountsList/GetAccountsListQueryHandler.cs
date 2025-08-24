using Application.Abstractions.Persistence;
using AutoMapper;
using MediatR;

namespace Application.Features.Accounts.Queries.GetAccountsList;

public class GetAccountsListQueryHandler(IMapper mapper, IAccountRepository accountRepository)
    : IRequestHandler<GetAccountsListQuery, GetAccountsListQueryResponse>
{
    private readonly IAccountRepository _accountRepository = accountRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<GetAccountsListQueryResponse> Handle(GetAccountsListQuery request,
        CancellationToken cancellationToken)
    {
        var list = await _accountRepository.ListAllAsync();

        return new GetAccountsListQueryResponse
        {
            Data = _mapper.Map<List<AccountDto>>(list)
        };
    }
}