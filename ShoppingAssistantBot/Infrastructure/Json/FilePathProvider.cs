public class FilePathProvider : IFilePathProvider
{
    private readonly string _filePathBotResponses;
    private readonly string _filePathErrorMessages;

    public FilePathProvider(string filePathBotResponses, string filePathErrorMessages)
    {
        _filePathBotResponses = filePathBotResponses;
        _filePathErrorMessages = filePathErrorMessages;
    }

    public string GetPath(FileType fileType) => fileType switch
    {
        FileType.ErrorMessages => _filePathErrorMessages,
        FileType.BotResponses => _filePathBotResponses,
        _ => throw new ArgumentException(ErrorMessages.FileTypeNotRecognized)
    };
}