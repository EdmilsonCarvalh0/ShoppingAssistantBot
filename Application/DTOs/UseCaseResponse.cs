public record UseCaseResponse
{
    public required string ResponseKey { get; init; }
    public Dictionary<string, string>? DynamicData { get; init; }
}