public record UseCaseErrorResponse
{
    public required string ErrorKey { get; init; }
    public Dictionary<string, string>? DynamicData { get; init; }
}