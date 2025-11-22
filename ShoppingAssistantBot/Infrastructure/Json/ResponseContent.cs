using Newtonsoft.Json;
using Telegram.Bot.Types.ReplyMarkups;

public class ResponseContent
{
    [JsonProperty("text")]
    public string Text { get; set; } = string.Empty;


    // TODO: criar o converter
    [JsonProperty("keyboardMarkup")]
    [JsonConverter(typeof(InlineKeyboardMarkupConverter))]
    public InlineKeyboardMarkup? KeyboardMarkup { get; set; }


    // TODO: considerar o uso do State no contexto da lógica da aplicação
    // [JsonProperty("userState")]
    // public UserState UserState { get; set; }
}