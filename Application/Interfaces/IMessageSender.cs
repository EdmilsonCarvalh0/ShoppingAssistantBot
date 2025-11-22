public interface IMessageSender
{
    public Task SendMessageAsync(UseCaseResponse response, long UserId, CancellationToken cancellationToken);
    public Task SendErrorAsync(UseCaseErrorResponse response, long userId, CancellationToken cancellationToken);
}