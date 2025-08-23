using AutoMapper;

namespace Application.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Domain.Entities.Transaction, Features.Transactions.Queries.GetTransactionDetail.TransactionDetailDto>();
        CreateMap<Domain.Entities.Transaction, Features.Transactions.Queries.GetTransactionsList.TransactionsListDto>();
        CreateMap<Domain.Entities.Transaction, Features.Transactions.Commands.CreateTransaction.CreatedTransactionDto>();

        CreateMap<Domain.Entities.Category, Features.Transactions.Queries.GetTransactionDetail.CategoryDto>();
        CreateMap<Domain.Entities.Category, Features.Transactions.Queries.GetTransactionsList.CategoryDto>();
    }
}

