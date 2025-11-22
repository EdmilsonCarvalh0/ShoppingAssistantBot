using Microsoft.Extensions.Hosting;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

public class UpdateController
{
    private readonly ITelegramBotClient _bot;
    private IHostApplicationLifetime _appLifeTime;
    private IContextFactory _contextFactory;
    private IUseCase _useCase;
    private IMessageSender _messageSender;
    private IExceptionResponseMapper _exceptionMapper;

    public UpdateController(ITelegramBotClient bot, IHostApplicationLifetime lifeTime,
                            IContextFactory contextFactory, IMessageSender messageSender,
                            IUseCase useCase, IExceptionResponseMapper exceptionMapper)
    {
        _bot = bot;
        _appLifeTime = lifeTime;
        _contextFactory = contextFactory;
        _messageSender = messageSender;
        _useCase = useCase;
        _exceptionMapper = exceptionMapper;
    }

    public void Start()
    {
        _bot.StartReceiving(
            HandleUpdateAsync,
            HandleErrorAsync,
            new ReceiverOptions
            {
                AllowedUpdates = Array.Empty<UpdateType>()
            },
            cancellationToken: _appLifeTime.ApplicationStopping
        );
    }

    private async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
    {
        var context = _contextFactory.Create(update, cancellationToken);

        try
        {
            var useCaseResponse = _useCase.HandleAsync(context).Result;
            await _messageSender.SendMessageAsync(useCaseResponse, context.UserId, cancellationToken);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(ex, context.UserId, cancellationToken);
        }
    }

    // TODO: resolver problemas das mensagens de erro em caso de exceção lançada, já que as mensagens são advindas
    // de BotResponse com getResponse() dentro de MessagerSender
    private async Task HandleExceptionAsync(Exception ex, long userId, CancellationToken cancellationToken)
    {
        var errorResponse = _exceptionMapper.Map(ex);
        await _messageSender.SendErrorAsync(errorResponse, userId, cancellationToken);
    }

    private Task HandleErrorAsync(ITelegramBotClient botClient, Exception ex, CancellationToken cancellationToken)
    { 
        // TODO: implementar sistema de Log para registro de erros.
        return Task.CompletedTask;
    }
}