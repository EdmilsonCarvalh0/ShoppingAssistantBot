

using Telegram.Bot.Types;

public record BotRequestContext
{
    public long UserId { get; }
    public CallbackQuery? CallbackQuery { get; }
    public Message? Message { get; }
    public CancellationToken CancellationToken { get; }

    public BotRequestContext(long userId, CallbackQuery? callbackQuery, Message? message, CancellationToken cancellationToken)
    {
        UserId = userId;
        CallbackQuery = callbackQuery;
        Message = message;
        CancellationToken = cancellationToken;
    }
}