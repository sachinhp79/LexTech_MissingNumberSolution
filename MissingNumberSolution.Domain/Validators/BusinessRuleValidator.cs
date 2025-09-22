using FluentValidation;

namespace MissingNumberSolution.Domain.Validators
{
    public class BusinessRuleValidator : AbstractValidator<int[]>
    {
        public BusinessRuleValidator()
        {
            RuleFor(x => x)
                .Must(x => !x.Any(n => n < 0))
                .WithMessage("Input data Array cannot contain negative numbers");

            RuleFor(x => x)
                .Must(x => x.Distinct().Count() == x.Length)
                .WithMessage("Input data Array cannot contain duplicate numbers");

            RuleFor(x => x)
                .Must(CheckIfOnlyOneNumberIsMissingInSequence)
                .WithMessage("Array must be sequential with exactly one missing number");
            RuleFor(x => x)
                .Must(CheckIfOnlyNumberIsMissingOnceInSequence)
                .WithMessage("Array must be sequential and should contain exactly one missing number and only once.");
        }

        private bool CheckIfOnlyOneNumberIsMissingInSequence(int[] numbers)
        {
            if (numbers == null || numbers.Length == 0) return false;

            Array.Sort(numbers);
            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] - numbers[i - 1] > 2) return false;
            }
            return true;
        }

        private bool CheckIfOnlyNumberIsMissingOnceInSequence(int[] numbers)
        {
            if (numbers == null || numbers.Length == 0) return false;
            Array.Sort(numbers);
            int missingCount = 0;
            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] - numbers[i - 1] > 1)
                {
                    missingCount += (numbers[i] - numbers[i - 1] - 1);
                    if (missingCount > 1) return false;
                }
            }
            return missingCount <= 1;
        }
    }
}