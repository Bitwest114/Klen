namespace VillaKlen.ViewModels;

// На комп'ютері й телефоні історія зберігається у файлі.
// Браузер підставляє власні функції збереження.
public static class OrderStorage
{
    private static string OrderFile => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VillaKlen", "orders.json");

    public static Func<string?> Read { get; set; } =
        () => File.Exists(OrderFile) ? File.ReadAllText(OrderFile) : null;

    public static Action<string> Write { get; set; } = json =>
    {
        Directory.CreateDirectory(Path.GetDirectoryName(OrderFile)!);
        File.WriteAllText(OrderFile, json);
    };
}
