namespace VillaKlen.ViewModels;

// Під час запуску застосунок підключає збереження в localStorage.
public static class OrderStorage
{
    private static string? _memory;
    public static Func<string?> Read { get; set; } = () => _memory;
    public static Action<string> Write { get; set; } = json => _memory = json;
}
