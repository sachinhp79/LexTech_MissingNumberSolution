using FluentValidation;

namespace MissingNumberSolution.Application.Validators
{
    public class RequestValidator : AbstractValidator<int[]>
    {
        public RequestValidator()
        {
            RuleFor(x => x)
                .NotNull()
                .WithMessage("Input data array cannot be null");

            RuleFor(x => x.Length)
                .GreaterThan(0)
                .WithMessage("Input data array cannot be empty");

            RuleFor(x => x.Length)
                .GreaterThan(1)
                .WithMessage("Input data array should contain more than 1 number.");
        }
    }
}

