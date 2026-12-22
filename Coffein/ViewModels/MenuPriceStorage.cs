using System.Text.Json;

namespace Coffein.ViewModels;

public static class MenuPriceStorage
{
    private static string Folder => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Coffein");
    private static string FilePath => Path.Combine(Folder, "prices.json");

    public static Dictionary<string, int> Read() => File.Exists(FilePath)
        ? JsonSerializer.Deserialize(File.ReadAllText(FilePath), OrderJsonContext.Default.DictionaryStringInt32) ?? new()
        : new();

    public static void Write(Dictionary<string, int> prices)
    {
        Directory.CreateDirectory(Folder);
        var temporaryFile = FilePath + ".tmp";
        File.WriteAllText(temporaryFile, JsonSerializer.Serialize(prices, OrderJsonContext.Default.DictionaryStringInt32));
        File.Move(temporaryFile, FilePath, overwrite: true);
    }
}
