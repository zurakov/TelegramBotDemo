using System;
using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot.Types;

namespace TelegramBotDemo.Brokers.Telegrams
{
    public interface ITelegramBroker
    {
        void StartReceivingAsync(
            Func<Update, CancellationToken, Task> updateHandler,
            Func<Exception, CancellationToken, Task> errorHandler,
            CancellationToken cancellationToken);

        ValueTask SendMessageAsync(
            long chatId,
            string text,
            CancellationToken cancellationToken = default);
    }
}
