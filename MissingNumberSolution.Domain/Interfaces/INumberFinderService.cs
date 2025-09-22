namespace MissingNumberSolution.Domain.Interfaces
{
    public interface INumberFinderService<TRequest, TResponse>
    {
        Task<TResponse> FindMissingNumber(TRequest numbers);
    }
}
