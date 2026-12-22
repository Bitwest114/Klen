using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Coffein.Views;

public partial class ReceiptWindow : Window
{
    public ReceiptWindow() => InitializeComponent();

    private void CloseReceipt(object? sender, RoutedEventArgs e) => Close();
}
