using System.Numerics;
using FluentValidation.Results;
using MissingNumberSolution.Domain.Exceptions;
using MissingNumberSolution.Domain.Validators;

namespace MissingNumberSolution.Domain.Helpers
{
    public class BusinessValidationHelper
    {
        private readonly BusinessRuleValidator _validator;

        public BusinessValidationHelper(BusinessRuleValidator inputDataValidator)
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
                throw new BusinessValidationException("Business Validation failed. " + allErrors, nameof(numbers));
            }

            return validationResult;
        }
    }
}

