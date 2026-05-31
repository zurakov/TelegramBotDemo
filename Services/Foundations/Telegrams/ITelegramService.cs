using System;
using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot.Types;

namespace TelegramBotDemo.Services.Foundations.Telegrams
{
    public interface ITelegramService
    {
        void StartListening(CancellationToken cancellationToken);
        Task HandleUpdateAsync(Update update, CancellationToken cancellationToken);
    }
}
