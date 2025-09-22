using MissingNumberSolution.Domain.Enums;

namespace MissingNumberSolution.Application.Interfaces
{
    public interface ILoggerService
    {
        Task LogInformation(string message, LogLevel? logLevel);
    }
}
