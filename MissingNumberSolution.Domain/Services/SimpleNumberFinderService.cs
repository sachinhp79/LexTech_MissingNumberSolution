using MissingNumberSolution.Domain.Helpers;
using MissingNumberSolution.Domain.Interfaces;

namespace MissingNumberSolution.Domain.Services
{
    /// <summary>
    /// Domain service for finding a missing number in a sequence of integers.
    /// Implements the <see cref="INumberFinderService{int}"/> interface.
    /// <para>
    /// This service belongs to the Domain (Core) layer in Clean Architecture.
    /// </para>
    /// </summary>
    public class SimpleNumberFinderService : INumberFinderService<int[], int>
    {
        private readonly BusinessValidationHelper _validationHelper;

        public SimpleNumberFinderService(BusinessValidationHelper businessValidationHelper)
        {
            _validationHelper = businessValidationHelper ?? throw new ArgumentNullException(nameof(businessValidationHelper)); ;
        }

        /// <summary>
        /// Finds the missing number in a sequence of consecutive integers.
        /// Assumes the input array contains numbers from 1 to n with one missing.
        /// Uses the sum formula to determine the missing value.
        /// </summary>
        /// <param name="numbers">An array of integers with one missing number in the sequence.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains the missing number.
        /// </returns>
        public async Task<int> FindMissingNumber(int[] numbers)
        {
            _ = await _validationHelper.ValidateAsync(numbers);

            Array.Sort(numbers);

            if (!IsNumberMissing(numbers))
            {
                return -1; // No number is missing
            }

            // calculate the expected sum manually
            var actualtotal = numbers.Sum();

            // Since one number is missing
            var expectedLength = numbers.Length + 1;

            var expectedTotal = CalculateExpectedTotal(numbers).Result;
            return await Task.FromResult(expectedTotal - actualtotal);
        }

        /// <summary>
        /// Calculates the expected total sum of the complete sequence including the missing number.
        /// </summary>
        /// <param name="numbers">The sorted array of numbers with one missing value.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains
        /// the expected sum of the complete sequence.
        /// </returns>
        private static Task<int> CalculateExpectedTotal(int[] numbers)
        {
            var firstNumber = numbers[0];
            var lastNumber = numbers[numbers.Length - 1];
            var expectedTotal = Enumerable.Range(firstNumber, lastNumber - firstNumber + 1).Sum();
            return Task.FromResult(expectedTotal);
        }

        private bool IsNumberMissing(int[] numbers)
        {
            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] - numbers[i - 1] > 1)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
