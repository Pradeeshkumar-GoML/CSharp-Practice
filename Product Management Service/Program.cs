using Microsoft.Extensions.DependencyInjection;
using ProductManagement.Core.Interfaces;
using ProductManagement.Core.Services;
using ProductManagement.Infrastructure.Repositories;
using ProductManagement.Logging;
using ProductManagement.Presentation;

namespace ProductManagement;

class Program
{
    static async Task Main(string[] args)
    {
        var baseDirectory = Directory.GetCurrentDirectory();
        var dataPath = Path.Combine(baseDirectory, "Data", "products.json");
        var logPath = Path.Combine(baseDirectory, "Logs", "application.log");

        var services = new ServiceCollection();

        services.AddSingleton<ILogger>(new ConsoleLogger(logPath));
        services.AddSingleton<IProductRepository>(sp => new ProductRepository(dataPath, sp.GetRequiredService<ILogger>()));
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IAnalyticsService, AnalyticsService>();
        services.AddScoped<ConsoleUI>();

        var serviceProvider = services.BuildServiceProvider();
        var logger = serviceProvider.GetRequiredService<ILogger>();

        try
        {
            logger.Info("Application started");
            var ui = serviceProvider.GetRequiredService<ConsoleUI>();
            await ui.RunAsync();
            logger.Info("Application closed");
        }
        catch (Exception ex)
        {
            logger.Error("Fatal error", ex);
            Console.WriteLine($"Fatal error: {ex.Message}");
        }
    }
}
