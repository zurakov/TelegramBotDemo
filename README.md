# TelegramBotDemo

A simple .NET 9 Console Application demonstrating how to create a Telegram Bot using C# and Clean Architecture principles.

## Architecture

The project follows a simplified version of "The Standard" architecture:

*   **Brokers:** The `TelegramBroker` is the only component that communicates directly with the `Telegram.Bot` SDK. It has no business logic.
*   **Foundation Services:** The `TelegramService` contains the core logic (e.g., handling the `/start` command) and uses the broker to send and receive messages.

## Prerequisites

*   .NET 9 SDK

## How to create a bot with BotFather

1.  Open Telegram and search for **@BotFather**.
2.  Send the `/newbot` command.
3.  Follow the instructions to choose a name and a username for your bot.
4.  BotFather will give you a **token** (e.g., `123456789:ABCdefGhIJKlmNoPQRsTUVwxyZ`). Keep this token secret!

## How to run the project

1.  Open `appsettings.json`.
2.  Replace `YOUR_BOT_TOKEN_HERE` with the token you got from BotFather.
3.  Open a terminal in the project directory.
4.  Run the application using the command:

    ```bash
    dotnet run
    ```

5.  Open Telegram, find your bot, and send the `/start` command.
6.  The bot should reply with "Hello World!".
