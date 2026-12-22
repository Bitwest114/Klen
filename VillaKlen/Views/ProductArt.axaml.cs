using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using VillaKlen.ViewModels;

namespace VillaKlen.Views;

public partial class ProductArt : UserControl
{
    private static readonly Dictionary<string, Bitmap> Photos = new();

    public ProductArt()
    {
        InitializeComponent();
        DataContextChanged += (_, _) =>
        {
            if (DataContext is not Product product) return;
            if (!product.HasPhoto) { Photo.Source = null; return; }
            if (!Photos.TryGetValue(product.ImageName, out var bitmap))
            {
                using var stream = AssetLoader.Open(new Uri($"avares://VillaKlen/Assets/Products/{product.ImageName}.jpg"));
                bitmap = new Bitmap(stream);
                Photos[product.ImageName] = bitmap;
            }
            Photo.Source = bitmap;
        };
    }
}
