using MissingNumberSolution.Application.Exceptions;
using MissingNumberSolution.Application.Interfaces;
using MissingNumberSolution.Domain.Enums;
using MissingNumberSolution.Domain.Exceptions;
using MissingNumberSolution.Infrastructure.Exceptions;

namespace MissingNumberSolution.Client
{
    /*
    Pseudocode plan:
    1. Use C# primary constructor syntax on the class: `internal class AppRunner(IDataParser<string> dataParser)`
    2. Capture the constructor parameter into a private readonly field: `_dataParser = dataParser`
    3. Remove the explicit constructor method body.
    4. Preserve the existing `Run` method and its behavior.
    */

    /// <summary>
    /// AppRunner is a concise, intent-revealing name for the component
    /// that initializes and starts the client-side application.
    /// Replaces the prior `StartApp` identifier.
    /// </summary>
    public class AppRunner(IDataParser<string> dataParser, ILoggerService loggerService, IFindMissingNumberInteractor<int[], int> findMissingNumberInteractor)
    {
        private readonly IDataParser<string> _dataParser = dataParser;
        private readonly ILoggerService _loggerService = loggerService;
        private readonly IFindMissingNumberInteractor<int[], int> _findMissingNumberInteractor = findMissingNumberInteractor;

        /// <summary>
        /// Starts the client application. Place initialization and startup logic here.
        /// </summary>
        public async Task Run()
        {
            Console.WriteLine("Find the Missing Number from sequence of numbers (numbers from 0..n with one missing)");
            Console.WriteLine("Enter comma-separated numbers (e.g. 0,1,2,4,5):");


            var inputData = Console.ReadLine() ?? string.Empty;
            try
            {
                if (string.IsNullOrWhiteSpace(inputData))
                {
                    throw new ArgumentException("Input cannot be empty. Please provide a valid comma-separated list of numbers.");
                }


                var parsedData = await _dataParser.ParseDataAsync(inputData);

                int[] inputDataArray = parsedData.Select(i => int.Parse(i)).ToArray();

                var result = await _findMissingNumberInteractor.ExecuteAsync(inputDataArray);

                if (result < 0)
                {
                    await _loggerService.LogInformation("No missing number found in the sequence.", LogLevel.INFORMATION);
                    return;
                }

                await _loggerService.LogInformation($"Missing number is: {result}", LogLevel.INFORMATION);
            }
            catch (ArgumentException ex)
            {
                await _loggerService.LogInformation($"Invalid Data Error: {ex.Message}", LogLevel.ERROR);
                return;
            }
            catch (BusinessValidationException ex)
            {
                await _loggerService.LogInformation($"Business Validation Error: {ex.Message}", LogLevel.ERROR);
                return;
            }
            catch (RequestValidationException ex)
            {
                await _loggerService.LogInformation($"Request data Validation Error: {ex.Message}", LogLevel.ERROR);
                return;
            }
            catch (DataParsingException ex)
            {
                await _loggerService.LogInformation($"Data Parsing Error: {ex.Message}", LogLevel.ERROR);
                return;
            }
            catch (Exception ex)
            {
                await _loggerService.LogInformation($"An unexpected error occurred: {ex.Message}", LogLevel.ERROR);
            }

        }
    }
}
