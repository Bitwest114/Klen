namespace Coffein.ViewModels;

// Чеки зберігаються у файлі в локальній папці користувача.
public static class OrderStorage
{
    private static string Folder => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Coffein");
    private static string FilePath => Path.Combine(Folder, "orders.json");

    public static string? Read()
    {
        if (File.Exists(FilePath)) return File.ReadAllText(FilePath);
        // Зберігаємо доступ до чеків із попередньої версії Klen.
        var previousFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Klen", "orders.json");
        return File.Exists(previousFile) ? File.ReadAllText(previousFile) : null;
    }

    public static void Write(string json)
    {
        Directory.CreateDirectory(Folder);
        var temporaryFile = FilePath + ".tmp";
        File.WriteAllText(temporaryFile, json);
        File.Move(temporaryFile, FilePath, overwrite: true);
    }
}
