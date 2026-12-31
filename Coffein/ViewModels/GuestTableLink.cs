using Avalonia.Media.Imaging;

namespace Coffein.ViewModels;

public sealed class GuestTableLink(int table, string url, Bitmap qrImage)
{
    public int Table { get; } = table;
    public string Url { get; } = url;
    public Bitmap QrImage { get; } = qrImage;
}
