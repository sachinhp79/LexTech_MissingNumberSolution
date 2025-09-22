using MissingNumberSolution.Application.Exceptions;
using MissingNumberSolution.Application.Interfaces;
using MissingNumberSolution.Client;
using MissingNumberSolution.Domain.Enums;
using MissingNumberSolution.Domain.Exceptions;
using Moq;

namespace MissingNumberSolution.Tests.Client
{
    public class MissingNumberSolution_Client_Tests
    {
        [Fact]
        public async Task AppRunner_Run_ValidInput_LogsMissingNumber()
        {
            var originalIn = Console.In;
            try
            {
                // prepare console input
                Console.SetIn(new StringReader("0,1,3"));

                var mockParser = new Mock<IDataParser<string>>();
                mockParser.Setup(p => p.ParseDataAsync(It.IsAny<string>()))
                          .ReturnsAsync(new[] { "0", "1", "3" });

                var mockLogger = new Mock<ILoggerService>();
                var mockInteractor = new Mock<IFindMissingNumberInteractor<int[], int>>();
                mockInteractor.Setup(i => i.ExecuteAsync(It.IsAny<int[]>())).ReturnsAsync(2);

                var runner = new AppRunner(mockParser.Object, mockLogger.Object, mockInteractor.Object);
                await runner.Run();

                mockLogger.Verify(l => l.LogInformation(It.Is<string>(s => s.Contains("Missing number is: 2")), LogLevel.INFORMATION), Times.Once);
            }
            finally
            {
                Console.SetIn(originalIn);
            }
        }

        [Fact]
        public async Task AppRunner_Run_EmptyInput_LogsInvalidDataError()
        {
            var originalIn = Console.In;
            try
            {
                Console.SetIn(new StringReader("\n")); // ReadLine -> empty string

                var mockParser = new Mock<IDataParser<string>>();
                var mockLogger = new Mock<ILoggerService>();
                var mockInteractor = new Mock<IFindMissingNumberInteractor<int[], int>>();

                var runner = new AppRunner(mockParser.Object, mockLogger.Object, mockInteractor.Object);
                await runner.Run();

                mockLogger.Verify(l => l.LogInformation(It.Is<string>(s => s.StartsWith("Invalid Data Error")), LogLevel.ERROR), Times.Once);
                // parser and interactor must not be called
                mockParser.Verify(p => p.ParseDataAsync(It.IsAny<string>()), Times.Never);
                mockInteractor.Verify(i => i.ExecuteAsync(It.IsAny<int[]>()), Times.Never);
            }
            finally
            {
                Console.SetIn(originalIn);
            }
        }

        [Fact]
        public async Task AppRunner_Run_RequestValidationException_LogsRequestValidationError()
        {
            var originalIn = Console.In;
            try
            {
                Console.SetIn(new StringReader("0,1,invalid"));

                var mockParser = new Mock<IDataParser<string>>();
                mockParser.Setup(p => p.ParseDataAsync(It.IsAny<string>()))
                          .ReturnsAsync(new[] { "0", "1", "invalid" });

                var mockLogger = new Mock<ILoggerService>();
                var mockInteractor = new Mock<IFindMissingNumberInteractor<int[], int>>();
                mockInteractor.Setup(i => i.ExecuteAsync(It.IsAny<int[]>()))
                              .ThrowsAsync(new RequestValidationException("bad request", "numbers"));

                var runner = new AppRunner(mockParser.Object, mockLogger.Object, mockInteractor.Object);
                await runner.Run();

                mockLogger.Verify(l => l.LogInformation(It.Is<string>(s => s.StartsWith("An unexpected error occurred:")), LogLevel.ERROR), Times.Once);
            }
            finally
            {
                Console.SetIn(originalIn);
            }
        }

        [Fact]
        public async Task AppRunner_Run_BusinessValidationException_LogsBusinessValidationError()
        {
            var originalIn = Console.In;
            try
            {
                Console.SetIn(new StringReader("0,1,1")); // duplicates -> business validation fail

                var mockParser = new Mock<IDataParser<string>>();
                mockParser.Setup(p => p.ParseDataAsync(It.IsAny<string>()))
                          .ReturnsAsync(new[] { "0", "1", "1" });

                var mockLogger = new Mock<ILoggerService>();
                var mockInteractor = new Mock<IFindMissingNumberInteractor<int[], int>>();
                mockInteractor.Setup(i => i.ExecuteAsync(It.IsAny<int[]>()))
                              .ThrowsAsync(new BusinessValidationException("business validation failed", "numbers"));

                var runner = new AppRunner(mockParser.Object, mockLogger.Object, mockInteractor.Object);
                await runner.Run();

                mockLogger.Verify(l => l.LogInformation(It.Is<string>(s => s.StartsWith("Business Validation Error")), LogLevel.ERROR), Times.Once);
            }
            finally
            {
                Console.SetIn(originalIn);
            }
        }
    }
}
