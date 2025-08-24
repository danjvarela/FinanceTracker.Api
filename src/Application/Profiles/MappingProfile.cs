using AutoMapper;

namespace Application.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Domain.Entities.Transaction, Features.Transactions.Queries.GetTransactionDetail.TransactionDto>();
        CreateMap<Domain.Entities.Transaction, Features.Transactions.Queries.GetTransactionsList.TransactionDto>();
        CreateMap<Domain.Entities.Transaction, Features.Transactions.Commands.CreateTransaction.TransactionDto>();
        CreateMap<Features.Transactions.Commands.CreateTransaction.CreateTransactionCommand, Domain.Entities.Transaction>();
        CreateMap<Features.Transactions.Commands.UpdateTransaction.UpdateTransactionCommand, Domain.Entities.Transaction>();

        CreateMap<Features.Categories.Commands.CreateCategory.CreateCategoryCommand, Domain.Entities.Category>();
        CreateMap<Features.Categories.Commands.UpdateCategory.UpdateCategoryCommand, Domain.Entities.Category>();
        CreateMap<Domain.Entities.Category, Features.Categories.Commands.CreateCategory.CategoryDto>();
        CreateMap<Domain.Entities.Category, Features.Categories.Queries.GetCategoryDetail.CategoryDto>();
        CreateMap<Domain.Entities.Category, Features.Categories.Queries.GetCategoriesList.CategoryDto>();

        CreateMap<Features.Accounts.Commands.CreateAccount.CreateAccountCommand, Domain.Entities.Account>();
        CreateMap<Features.Accounts.Commands.UpdateAccount.UpdateAccountCommand, Domain.Entities.Account>();
        CreateMap<Domain.Entities.Account, Features.Accounts.Commands.CreateAccount.AccountDto>();
        CreateMap<Domain.Entities.Account, Features.Accounts.Queries.GetAccountsList.AccountDto>();
        CreateMap<Domain.Entities.Account, Features.Accounts.Queries.GetAccountDetail.AccountDto>();
    }
}