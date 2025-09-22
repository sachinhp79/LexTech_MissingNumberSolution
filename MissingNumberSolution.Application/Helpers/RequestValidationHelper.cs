using FluentValidation.Results;
using MissingNumberSolution.Application.Exceptions;
using MissingNumberSolution.Application.Validators;

namespace MissingNumberSolution.Application.Helpers
{
    public class RequestValidationHelper
    {
        private readonly RequestValidator _validator;

        public RequestValidationHelper(RequestValidator inputDataValidator)
        {
            _validator = inputDataValidator ?? throw new ArgumentNullException(nameof(inputDataValidator));
        }

        public async Task<ValidationResult> ValidateAsync(int[] numbers)
        {
            var validationResult = await _validator.ValidateAsync(numbers);

            if (!validationResult.IsValid)
            {
                var allErrors = string.Join(", ", validationResult.Errors.Select(e =>
                 string.IsNullOrEmpty(e.PropertyName) ? e.ErrorMessage : $"{e.PropertyName}: {e.ErrorMessage}"));
                throw new RequestValidationException("Input data is not valid. " + allErrors, nameof(numbers));
            }

            return validationResult;
        }
    }
}

