namespace Klen.ViewModels;

// Чеки зберігаються у файлі в локальній папці користувача.
public static class OrderStorage
{
    private static string Folder => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Klen");
    private static string FilePath => Path.Combine(Folder, "orders.json");

    public static string? Read() => File.Exists(FilePath) ? File.ReadAllText(FilePath) : null;

    public static void Write(string json)
    {
        Directory.CreateDirectory(Folder);
        var temporaryFile = FilePath + ".tmp";
        File.WriteAllText(temporaryFile, json);
        File.Move(temporaryFile, FilePath, overwrite: true);
    }
}
