using FluentValidation.Results;
using MissingNumberSolution.Domain.Exceptions;
using MissingNumberSolution.Domain.Helpers;
using MissingNumberSolution.Domain.Services;
using MissingNumberSolution.Domain.Validators;

namespace MissingNumberSolution.Tests.Domain
{
    public class MissingNumberSolution_Domain_Tests
    {
        [Fact]
        public async Task BusinessValidationHelper_Valid_ReturnsValidationResult()
        {
            var helper = new BusinessValidationHelper(new BusinessRuleValidator());
            // sequence 0,1,2,4 (missing 3) - valid business rule (exactly one missing)
            var numbers = new[] { 0, 1, 2, 4 };
            ValidationResult result = await helper.ValidateAsync(numbers);
            Assert.True(result.IsValid);
        }

        [Fact]
        public async Task BusinessValidationHelper_InvalidNegative_ThrowsBusinessValidationException()
        {
            var helper = new BusinessValidationHelper(new BusinessRuleValidator());
            var numbers = new[] { 0, -1, 1 };
            await Assert.ThrowsAsync<BusinessValidationException>(async () => await helper.ValidateAsync(numbers));
        }

        [Fact]
        public async Task SimpleNumberFinderService_FindMissingNumber_ReturnsMissing()
        {
            var businessHelper = new BusinessValidationHelper(new BusinessRuleValidator());
            var service = new SimpleNumberFinderService(businessHelper);

            var numbers = new[] { 0, 1, 3, 4 }; // missing 2
            int missing = await service.FindMissingNumber(numbers);
            Assert.Equal(2, missing);
        }

        [Fact]
        public async Task SimpleNumberFinderService_NoMissing_ReturnsMinusOne()
        {
            var businessHelper = new BusinessValidationHelper(new BusinessRuleValidator());
            var service = new SimpleNumberFinderService(businessHelper);

            var numbers = new[] { 0, 1, 2, 3 };
            int missing = await service.FindMissingNumber(numbers);
            Assert.Equal(-1, missing);
        }

        [Fact]
        public async Task SimpleNumberFinderService_Invalid_ThrowsBusinessValidationException()
        {
            var businessHelper = new BusinessValidationHelper(new BusinessRuleValidator());
            var service = new SimpleNumberFinderService(businessHelper);

            // duplicate 1 will fail business rules
            var numbers = new[] { 0, 1, 1, 3 };
            await Assert.ThrowsAsync<BusinessValidationException>(async () => await service.FindMissingNumber(numbers));
        }
    }
}
