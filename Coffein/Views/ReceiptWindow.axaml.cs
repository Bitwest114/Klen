using Avalonia.Controls;
using Avalonia.Interactivity;
using Coffein.ViewModels;

namespace Coffein.Views;

public partial class ReceiptWindow : Window
{
    public ReceiptWindow()
    {
        InitializeComponent();
        var printer = ReceiptPrinter.DefaultPrinterName();
        PrinterLabel.Text = printer == null
            ? "Принтер за замовчуванням не налаштовано."
            : $"Принтер за замовчуванням · {printer}";
    }

    private void CloseReceipt(object? sender, RoutedEventArgs e) => Close();
}
