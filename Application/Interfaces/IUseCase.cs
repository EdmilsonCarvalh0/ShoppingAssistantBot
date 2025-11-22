public interface IUseCase
{
    public Task<UseCaseResponse> HandleAsync(BotRequestContext context);
}