using FluentValidation;

namespace Application.Features.Transactions.Commands.CreateTransaction;

public class CreateTransactionCommandValidator : AbstractValidator<CreateTransactionCommand>
{
    public CreateTransactionCommandValidator()

    {
        RuleFor(t => t.Description)
            .MaximumLength(128);

        RuleFor(t => t.Amount)
            .NotEmpty()
            .GreaterThan(0);

        RuleFor(t => t.Date)
            .NotEmpty();

        RuleFor(t => t.Type)
            .NotEmpty();

        RuleFor(t => t.CategoryId)
            .NotEmpty();

        RuleFor(t => t.AccountId)
            .NotEmpty();
    }

}
