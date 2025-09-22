using MissingNumberSolution.Application.Interfaces;
using MissingNumberSolution.Domain.Enums;

namespace MissingNumberSolution.Infrastructure.Services
{
    public class LoggerService : ILoggerService
    {
        public Task LogInformation(string message, LogLevel? logLevel = null!)
        {
            Console.WriteLine($"{logLevel} : {message}");
            return Task.CompletedTask;
        }

    }
}
