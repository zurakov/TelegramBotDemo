using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;

namespace TelegramBotDemo.Brokers.Telegrams
{
    public class TelegramBroker : ITelegramBroker
    {
        private readonly ITelegramBotClient telegramBotClient;

        public TelegramBroker(IConfiguration configuration)
        {
            string token = configuration[key: "TelegramBotToken"];

            this.telegramBotClient = new TelegramBotClient(token);
        }

        public void StartReceivingAsync(
            Func<Update, CancellationToken, Task> updateHandler,
            Func<Exception, CancellationToken, Task> errorHandler,
            CancellationToken cancellationToken)
        {
            var receiverOptions = new ReceiverOptions { AllowedUpdates = null };

            this.telegramBotClient.StartReceiving(
                updateHandler: (botClient, update, ct) => updateHandler(update, ct),
                errorHandler: (botClient, exception, source, ct) => errorHandler(exception, ct),
                receiverOptions: receiverOptions,
                cancellationToken: cancellationToken);
        }

        public async ValueTask SendMessageAsync(
            long chatId,
            string text,
            CancellationToken cancellationToken = default)
        {
            await this.telegramBotClient.SendMessage(
                chatId: chatId,
                text: text,
                cancellationToken: cancellationToken);
        }
    }
}
