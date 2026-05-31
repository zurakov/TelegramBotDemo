using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using TelegramBotDemo.Brokers.Telegrams;

namespace TelegramBotDemo.Services.Foundations.Telegrams
{
    public class TelegramService : ITelegramService
    {
        private readonly ITelegramBroker telegramBroker;
        private readonly ILogger<TelegramService> logger;

        public TelegramService(ITelegramBroker telegramBroker, ILogger<TelegramService> logger)
        {
            this.telegramBroker = telegramBroker;
            this.logger = logger;
        }

        public void StartListening(CancellationToken cancellationToken)
        {
            this.logger.LogInformation(message: "Bot is listening...");

            this.telegramBroker.StartReceivingAsync(
                updateHandler: HandleUpdateAsync,
                errorHandler: HandleErrorAsync,
                cancellationToken: cancellationToken);
        }

        public async Task HandleUpdateAsync(Update update, CancellationToken cancellationToken)
        {
            if (update.Type != UpdateType.Message || update.Message?.Text is null)
                return;

            long chatId = update.Message.Chat.Id;
            string text = update.Message.Text;

            this.logger.LogInformation(message: "Message from {ChatId}: {Text}", chatId, text);

            if (text == "/start")
            {
                await this.telegramBroker.SendMessageAsync(chatId, text: "Hello World!", cancellationToken);
            }
        }

        private Task HandleErrorAsync(Exception exception, CancellationToken cancellationToken)
        {
            this.logger.LogError(exception, message: "Polling error.");
            return Task.CompletedTask;
        }
    }
}
