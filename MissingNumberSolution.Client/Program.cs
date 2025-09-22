using Microsoft.Extensions.DependencyInjection;
using MissingNumberSolution.Client;

// Create a service collection
var services = new ServiceCollection();

// Register the dependencies for DI
services.AddDependencyRegistrations();
services.AddApplicationServices();

// Build the service provider
var serviceProvider = services.BuildServiceProvider();

var runner = serviceProvider.GetRequiredService<AppRunner>();
runner.Run();