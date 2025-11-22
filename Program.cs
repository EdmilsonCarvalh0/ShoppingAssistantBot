using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Telegram.Bot;

namespace ShoppingAssistantBot
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            var builder = Host.CreateDefaultBuilder(args)
                .ConfigureAppConfiguration((config) =>
                {
                    config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                }
            )
            .ConfigureServices((services) =>
            {
                services.AddSingleton<ITelegramBotClient>(provider =>
                {
                    var configuration = provider.GetRequiredService<IConfiguration>();
                    var botToken = configuration["BotSettings:Token"]
                                    ?? throw new InvalidOperationException(ErrorMessages.TokenNotFound);
                    
                    return new TelegramBotClient(botToken);
                });
                services.AddSingleton<IFilePathProvider>(provider =>
                {
                    var configuration = provider.GetRequiredService<IConfiguration>();

                    var pathNormal = configuration["FilePaths:BotResponses"] 
                                    ?? throw new InvalidOperationException(ErrorMessages.FilePathBotResponsesNotFound);

                    var pathError = configuration["FilePaths:ErrorMessages"]
                                    ?? throw new InvalidOperationException(ErrorMessages.FilePathBotResponsesNotFound);
                    
                    return new FilePathProvider(pathNormal, pathError);
                });
                services.AddSingleton<BotResponse>(provider =>
                {
                    var filePathProvider = provider.GetRequiredService<IFilePathProvider>();

                    return new BotResponse(filePathProvider);
                }); 
                
                services.AddSingleton<UpdateController>();
                services.AddTransient<IContextFactory>();
            }
            );
            
        }
    }
}