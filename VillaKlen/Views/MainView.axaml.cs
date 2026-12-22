using Avalonia.Controls;
using Avalonia;

namespace VillaKlen.Views;

public partial class MainView : UserControl
{
    public static readonly StyledProperty<int> ProductColumnsProperty =
        AvaloniaProperty.Register<MainView, int>(nameof(ProductColumns), 2);

    public int ProductColumns
    {
        get => GetValue(ProductColumnsProperty);
        private set => SetValue(ProductColumnsProperty, value);
    }

    public MainView()
    {
        InitializeComponent();
        SizeChanged += (_, _) => ProductColumns = Bounds.Width switch
        {
            >= 850 => 4,
            >= 600 => 3,
            _ => 2
        };
    }
}
