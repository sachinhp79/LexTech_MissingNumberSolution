using MissingNumberSolution.Application.Exceptions;
using MissingNumberSolution.Application.Helpers;
using MissingNumberSolution.Application.Interfaces;
using MissingNumberSolution.Domain.Interfaces;

namespace MissingNumberSolution.Application.Interactors
{
    public class FindMissingNumberInteractor<TRequest, TResponse>(
        INumberFinderService<TRequest, TResponse> numberFinderService,
        RequestValidationHelper requestValidationHelper
    ) : IFindMissingNumberInteractor<TRequest, TResponse>
    {
        private readonly INumberFinderService<TRequest, TResponse> _numberFinderService = numberFinderService;
        private readonly RequestValidationHelper _requestValidationHelper = requestValidationHelper;

        public async Task<TResponse> ExecuteAsync(TRequest numbers)
        {
            try 
            {
                // Fix: Cast or convert TRequest to int[] if possible
                if (numbers is int[] intArray)
                {
                    await _requestValidationHelper.ValidateAsync(intArray);
                }
                else
                {
                    throw new RequestValidationException($"Request Data is Invalid. Should be of {typeof(int[])}.", nameof(numbers));
                }

                return await _numberFinderService.FindMissingNumber(numbers);
            }
            catch (RequestValidationException)
            {
                throw;
            }
        }
    }
}
