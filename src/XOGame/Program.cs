using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using XOGame.Contracts;
using XOGame.Services;

namespace XOGame
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();

            using (var serviceScope = host.Services.CreateScope())
            {
                var services = serviceScope.ServiceProvider;

                try
                {
                    var console = services.GetRequiredService<IConsole>();
                    var errorHandler = services.GetRequiredService<ErrorHandler>();

                    // Set console title
                    console.SetTitle("XO Game - Tic-Tac-Toe");

                    // Run the complete game
                    var gameController = services.GetRequiredService<GameController>();
                    gameController.RunGame();
                }
                catch (Exception ex)
                {
                    // Handle any startup errors
                    var errorHandler = services.GetRequiredService<ErrorHandler>();
                    errorHandler.LogException(ex);
                    Console.WriteLine($"An error occurred: {ex.Message}");
                    Console.WriteLine("Press any key to exit...");
                    Console.ReadKey();
                }
            }
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureServices((hostContext, services) =>
                {
                    services.AddSingleton<IConsole, ConsoleWrapper>();
                    services.AddSingleton<ErrorHandler>();
                    services.AddSingleton<IValidationService, ValidationService>();
                    services.AddSingleton<IWinDetectionService, WinDetectionService>();
                    services.AddSingleton<IGameService, GameService>();
                    services.AddSingleton<IDisplayService, DisplayService>();
                    services.AddSingleton<GameController>();
                });
    }
}