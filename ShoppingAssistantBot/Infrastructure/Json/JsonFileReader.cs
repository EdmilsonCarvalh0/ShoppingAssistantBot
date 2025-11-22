using Newtonsoft.Json;

public static class JsonFileReader
{
    public static T ReadFromFile<T>(String filePath)
    {
        var content = File.ReadAllText(filePath);
        return JsonConvert.DeserializeObject<T>(content)!;
    }
}