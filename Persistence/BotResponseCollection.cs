using Newtonsoft.Json;

public class BotResponseCollection
{
    [JsonProperty("responses")]
    public Dictionary<string, ResponseContent> Responses { get; } = new();
}