using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Browser;
using VillaKlen;
using VillaKlen.ViewModels;

internal sealed partial class Program
{
    private static Task Main(string[] args)
    {
        OrderStorage.Read = BrowserStorage.Read;
        OrderStorage.Write = BrowserStorage.Write;
        return BuildAvaloniaApp().WithInterFont().StartBrowserAppAsync("out");
    }

    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>();
}

[SupportedOSPlatform("browser")]
internal static partial class BrowserStorage
{
    [JSImport("globalThis.klenStorage.read")]
    internal static partial string? Read();

    [JSImport("globalThis.klenStorage.write")]
    internal static partial void Write(string json);
}
