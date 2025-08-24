using FluentValidation;

namespace Application.Features.Transactions.Commands.CreateTransaction;

public class CreateTransactionCommandValidator : AbstractValidator<CreateTransactionCommand>
{
    public CreateTransactionCommandValidator()

    {
        RuleFor(t => t.Description)
            .MaximumLength(128);

        RuleFor(t => t.Amount)
            .NotNull()
            .GreaterThan(0);

        RuleFor(t => t.Date)
            .NotNull();

        RuleFor(t => t.Type)
            .NotNull();

        RuleFor(t => t.CategoryId)
            .NotNull();

        RuleFor(t => t.AccountId)
            .NotNull();
    }
}