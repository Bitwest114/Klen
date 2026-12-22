using Avalonia.Controls;
using Avalonia.Interactivity;
using Coffein.ViewModels;

namespace Coffein.Views;

public partial class CheckoutView : UserControl
{
    public CheckoutView() => InitializeComponent();

    private async void OpenReceipt(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not MainViewModel model || !model.CanViewBill) return;
        model.Notice = "";
        var window = new ReceiptWindow { DataContext = model };
        if (TopLevel.GetTopLevel(this) is Window owner)
            await window.ShowDialog(owner);
        else
            window.Show();
    }
}
