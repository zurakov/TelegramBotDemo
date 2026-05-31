using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TelegramBotDemo.Brokers.Telegrams;
using TelegramBotDemo.Services.Foundations.Telegrams;

namespace TelegramBotDemo
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            IHost host = Host.CreateDefaultBuilder(args)
                .ConfigureAppConfiguration(config =>
                {
                    config.SetBasePath(Directory.GetCurrentDirectory());
                    config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                })
                .ConfigureServices(services =>
                {
                    services.AddSingleton<ITelegramBroker, TelegramBroker>();
                    services.AddSingleton<ITelegramService, TelegramService>();
                })
                .Build();

            var telegramService = host.Services.GetRequiredService<ITelegramService>();
            var cts = new CancellationTokenSource();

            telegramService.StartListening(cts.Token);

            await host.RunAsync(cts.Token);
        }
    }
}
