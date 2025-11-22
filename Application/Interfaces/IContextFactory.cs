using Telegram.Bot.Types;

public interface IContextFactory
{
    BotRequestContext Create (Update update, CancellationToken cancellationToken);
}