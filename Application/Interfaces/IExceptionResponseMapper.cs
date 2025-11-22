public interface IExceptionResponseMapper
{
    UseCaseErrorResponse Map(Exception ex);
}