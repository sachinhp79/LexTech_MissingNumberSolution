using MissingNumberSolution.Domain.Helpers;
using MissingNumberSolution.Domain.Interfaces;
using System.Net.Http.Headers;

namespace MissingNumberSolution.Domain.Services
{
    /// <summary>
    /// This is another implementation of Service class which calculates the sum manually and finds the missing number 
    /// in the sequence of array. This demonstrates the SOLID principle, because we can use new service without modifying the 
    /// SimpleNumberFindingService implementation as I am using the INumberFinderService<int>
    /// </summary>
    /// <remarks>
    /// The service expects an array of integers that forms a sequence with one missing number.
    /// It calculates the expected sum of the complete sequence and compares it with the actual
    /// sum to find the missing number.
    /// </remarks>
    public class ManualSumNumberFinderService : INumberFinderService<int[], int>
    {
        private readonly BusinessValidationHelper _validationHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="ManualSumNumberFinderService"/> class.
        /// </summary>
        /// <param name="businessValidationHelper">The business validation helper used to validate input arrays.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="businessValidationHelper"/> is null.</exception>
        public ManualSumNumberFinderService(BusinessValidationHelper businessValidationHelper)
        {
            _validationHelper = businessValidationHelper ?? throw new ArgumentNullException(nameof(businessValidationHelper));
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
    }
}
