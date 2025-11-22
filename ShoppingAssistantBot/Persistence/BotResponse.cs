public class BotResponse
{
    private readonly IFilePathProvider _filePathProvider;
    private readonly BotResponseCollection BotResponseCollection;
    private readonly BotResponseCollection ErrorMessagesCollection;

    public BotResponse(IFilePathProvider filePathProvider)
    {
        _filePathProvider = filePathProvider;
        BotResponseCollection = LoadData(FileType.BotResponses);
        ErrorMessagesCollection = LoadData(FileType.ErrorMessages);
    }

    public ResponseContent GetResponseContent(string responseKey)
    {
        if (BotResponseCollection.Responses.TryGetValue(responseKey, out var content))
        {
            return content;
        }

        throw new KeyNotFoundException($"Chave de resposta '{responseKey}' não encontrada no repositório de mensagens padrão.");
    }

    public ResponseContent GetErrorContent(string errorKey)
    {
        if (ErrorMessagesCollection.Responses.TryGetValue(errorKey, out var content))
        {
            return content;
        }

        throw new KeyNotFoundException($"Chave de resposta '{errorKey}' não encontrada no repositório de mensagens de erro.");
    }

    private BotResponseCollection LoadData(FileType fileType)
    {
        return JsonFileReader.ReadFromFile<BotResponseCollection>(_filePathProvider.GetPath(fileType));
    }
}