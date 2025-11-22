using Telegram.Bot.Types;

public class ContextFactory : IContextFactory
{
    public BotRequestContext Create(Update update, CancellationToken cancellationToken)
    {
        return new BotRequestContext(
            userId: update.CallbackQuery?.From.Id ?? update.Message?.Chat.Id ?? 0,
            callbackQuery: update.CallbackQuery,
            message: update.Message,
            cancellationToken: cancellationToken
        );
    }
}