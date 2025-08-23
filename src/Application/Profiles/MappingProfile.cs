using AutoMapper;

namespace Application.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Domain.Entities.Transaction, Features.Transactions.Queries.GetTransactionDetail.TransactionDetailVm>();
        CreateMap<Domain.Entities.Transaction, Features.Transactions.Queries.GetTransactionsList.TransactionsListVm>();
        CreateMap<Domain.Entities.Transaction, Features.Transactions.Commands.CreateTransaction.CreatedTransactionDto>();

        CreateMap<Domain.Entities.Category, Features.Transactions.Queries.GetTransactionDetail.CategoryDto>();
        CreateMap<Domain.Entities.Category, Features.Transactions.Queries.GetTransactionsList.CategoryDto>();
    }
}

