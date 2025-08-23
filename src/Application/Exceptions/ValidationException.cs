using FluentValidation.Results;

namespace Application.Exceptions;

public class ValidationException : Exception
{
    public List<string> Errors { get; set; }

    public ValidationException(ValidationResult validationResult)
    {
        Errors = [];

        foreach (var error in validationResult.Errors)
        {
            Errors.Add(error.ErrorMessage);
        }
    }
}
