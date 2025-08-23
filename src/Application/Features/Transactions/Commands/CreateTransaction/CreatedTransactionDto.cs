using Domain.Enums;

namespace Application.Features.Transactions.Commands.CreateTransaction;

public class CategoryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
}

public class AccountDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
}

public class CreatedTransactionDto
{
    public string Description { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public DateTime Date { get; set; }

    public TransactionType Type { get; set; }

    public CategoryDto Category { get; set; } = default!;

    public AccountDto Account { get; set; } = default!;
}
