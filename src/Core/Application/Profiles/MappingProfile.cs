using Application.Features.Transactions;
using AutoMapper;
using Domain.Entities;

namespace Application.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Transaction, TransactionListVm>();
        CreateMap<Transaction, TransactionDetailVm>();

        CreateMap<Category, CategoryDto>();
    }
}

