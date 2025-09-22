using Microsoft.Extensions.DependencyInjection;
using MissingNumberSolution.Application.Helpers;
using MissingNumberSolution.Application.Interactors;
using MissingNumberSolution.Application.Interfaces;
using MissingNumberSolution.Application.Validators;
using MissingNumberSolution.Domain.Helpers;
using MissingNumberSolution.Domain.Interfaces;
using MissingNumberSolution.Domain.Services;
using MissingNumberSolution.Domain.Validators;
using MissingNumberSolution.Infrastructure.Parser;
using MissingNumberSolution.Infrastructure.Services;

namespace MissingNumberSolution.Client
{
    internal static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDependencyRegistrations(this IServiceCollection services)
        {
            services.AddTransient<BusinessRuleValidator>();
            services.AddTransient<INumberFinderService<int[], int>, SimpleNumberFinderService>();
            services.AddSingleton<ILoggerService, LoggerService>();
            services.AddTransient<BusinessValidationHelper>();
            services.AddScoped<IDataParser<string>, InputDataParser<string>>();
            services.AddTransient<AppRunner>();

            return services;
        }
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddSingleton<RequestValidator>();
            services.AddTransient<RequestValidationHelper>();
            services.AddTransient(typeof(IFindMissingNumberInteractor<,>), typeof(FindMissingNumberInteractor<,>));
            return services;
        }
    }
}
