namespace MissingNumberSolution.Application.Interfaces
{
    public interface IFindMissingNumberInteractor<TRequest, TResponse>
    {
        Task<TResponse> ExecuteAsync(TRequest numbers);
    }
}