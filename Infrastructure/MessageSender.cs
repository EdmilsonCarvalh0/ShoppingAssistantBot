using Telegram.Bot;

public class MessageSender : IMessageSender
{
    private ITelegramBotClient _botClient;
    private readonly BotResponse _botResponse;
    
    public MessageSender(ITelegramBotClient botClient, BotResponse botResponse)
    {
        _botClient = botClient;
        _botResponse = botResponse;

    }

    public async Task SendMessageAsync(UseCaseResponse useCaseResponse, long userId, CancellationToken cancellationToken)
    {
        var responseContent = _botResponse.GetResponseContent(useCaseResponse.ResponseKey);
        
        await _botClient.SendMessage(
            chatId: userId,
            text: responseContent.Text,
            replyMarkup: responseContent.KeyboardMarkup,
            cancellationToken: cancellationToken
        );
    }

    public async Task SendErrorAsync(UseCaseErrorResponse useCaseResponse, long userId, CancellationToken cancellationToken)
    {
        var errorContent = _botResponse.GetErrorContent(useCaseResponse.ErrorKey);

        await _botClient.SendMessage(
            chatId: userId,
            text: errorContent.Text,
            replyMarkup: errorContent.KeyboardMarkup,
            cancellationToken: cancellationToken
        );
    }
}