using FluentValidation.Results;
using MissingNumberSolution.Application.Exceptions;
using MissingNumberSolution.Application.Helpers;
using MissingNumberSolution.Application.Interactors;
using MissingNumberSolution.Application.Validators;
using MissingNumberSolution.Domain.Interfaces;
using Moq;

namespace MissingNumberSolution.Tests.Application
{
    public class MissingNumberSolution_Application_Tests
    {
        [Fact]
        public async Task RequestValidationHelper_Valid_ReturnsValidationResult()
        {
            var helper = new RequestValidationHelper(new RequestValidator());
            var numbers = new[] { 0, 1, 2 };
            ValidationResult result = await helper.ValidateAsync(numbers);
            Assert.True(result.IsValid);
        }

        [Fact]
        public async Task RequestValidationHelper_Invalid_ThrowsRequestValidationException()
        {
            var helper = new RequestValidationHelper(new RequestValidator());
            var empty = Array.Empty<int>();
            await Assert.ThrowsAsync<RequestValidationException>(async () => await helper.ValidateAsync(empty));
        }

        [Fact]
        public async Task FindMissingNumberInteractor_Valid_ReturnsValueFromService()
        {
            var numbers = new[] { 0, 1, 3 }; // missing 2
            var mockService = new Mock<INumberFinderService<int[], int>>();
            mockService.Setup(s => s.FindMissingNumber(It.IsAny<int[]>())).ReturnsAsync(2);

            var requestHelper = new RequestValidationHelper(new RequestValidator());
            var interactor = new FindMissingNumberInteractor<int[], int>(mockService.Object, requestHelper);

            int result = await interactor.ExecuteAsync(numbers);
            Assert.Equal(2, result);
            mockService.Verify(s => s.FindMissingNumber(It.Is<int[]>(a => a.SequenceEqual(numbers))), Times.Once);
        }

        [Fact]
        public async Task FindMissingNumberInteractor_NonIntRequest_ThrowsRequestValidationException()
        {
            // instantiate interactor so TRequest is object; method will throw when request is not int[]
            var mockService = new Mock<INumberFinderService<object, int>>();
            var requestHelper = new RequestValidationHelper(new RequestValidator());
            var interactor = new FindMissingNumberInteractor<object, int>(mockService.Object, requestHelper);

            await Assert.ThrowsAsync<RequestValidationException>(async () => await interactor.ExecuteAsync("not-an-array" as object));
            // service must not be called
            mockService.Verify(s => s.FindMissingNumber(It.IsAny<object>()), Times.Never);
        }
    }
}
