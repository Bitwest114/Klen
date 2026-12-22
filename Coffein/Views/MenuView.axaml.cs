using Avalonia.Controls;
using Avalonia;

namespace Coffein.Views;

public partial class MenuView : UserControl
{
    public static readonly StyledProperty<int> ProductColumnsProperty =
        AvaloniaProperty.Register<MenuView, int>(nameof(ProductColumns), 2);

    public int ProductColumns
    {
        get => GetValue(ProductColumnsProperty);
        private set => SetValue(ProductColumnsProperty, value);
    }

    public MenuView()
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
