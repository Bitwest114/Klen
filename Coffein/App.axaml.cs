using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Coffein.ViewModels;
using Coffein.Views;

namespace Coffein;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var viewModel = new MainViewModel();
            desktop.MainWindow = new MainWindow { DataContext = viewModel };
            var guestServer = new GuestMenuServer(viewModel);
            try
            {
                guestServer.StartAsync().GetAwaiter().GetResult();
                var links = guestServer.CreateLinks();
                var status = guestServer.HasNetworkAddress
                    ? "Меню доступне телефонам у тій самій мережі Wi-Fi."
                    : "Під’єднай комп’ютер до Wi-Fi, щоб показати QR-коди.";
                viewModel.SetGuestMenu(links, status);
            }
            catch (Exception)
            {
                viewModel.SetGuestMenu(Array.Empty<GuestTableLink>(),
                    "Не вдалося запустити гостьове меню. Перевір, чи порт 5071 вільний.");
            }
            desktop.Exit += async (_, _) => await guestServer.DisposeAsync();
        }
        base.OnFrameworkInitializationCompleted();
    }
}
