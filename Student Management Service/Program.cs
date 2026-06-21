using Microsoft.Extensions.DependencyInjection;
using StudentManagement.Core.Interfaces;
using StudentManagement.Core.Services;
using StudentManagement.Infrastructure.Repositories;
using StudentManagement.Infrastructure.Api;
using StudentManagement.Logging;
using StudentManagement.Presentation;

namespace StudentManagement;

class Program
{
    static async Task Main(string[] args)
    {
        var baseDirectory = Directory.GetCurrentDirectory();
        var dataPath = Path.Combine(baseDirectory, "Data", "students.json");
        var logPath = Path.Combine(baseDirectory, "Logs", "application.log");

        var services = new ServiceCollection();

        services.AddSingleton<ILogger>(new ConsoleLogger(logPath));
        services.AddSingleton<IStudentRepository>(sp => new StudentRepository(dataPath, sp.GetRequiredService<ILogger>()));
        services.AddHttpClient<IApiClient, ApiClient>()
            .ConfigureHttpClient(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(10);
            })
            .ConfigurePrimaryHttpMessageHandler(() =>
            {
                var handler = new HttpClientHandler();
                handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
                return handler;
            });
        services.AddScoped<IStudentService, StudentService>();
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
