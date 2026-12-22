using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Coffein.ViewModels;

// Один пункт меню. ImageName відповідає назві фото в Assets/Products.
public record Product(string Name, string Category, int Price, string ImageName)
{
    public string PriceText => $"{Price} ₴";
    public bool HasPhoto => !string.IsNullOrEmpty(ImageName);
}

public partial class CartItem : ObservableObject
{
    public Product Product { get; }
    [ObservableProperty] private int quantity = 1;
    public string Name => Product.Name;
    public string TotalText => $"{Product.Price * Quantity} ₴";
    public CartItem(Product product) => Product = product;
    partial void OnQuantityChanged(int value) => OnPropertyChanged(nameof(TotalText));
}

public record SavedOrder(int Table, string Items, int Total, DateTime Created,
    string Waiter = "—", string Payment = "—", string Status = "Закрито",
    DateTime? ClosedAt = null, Guid Id = default)
{
    public string TimeText => (ClosedAt ?? Created).ToString("HH:mm");
    public string TableText => Table == 0 ? "З собою" : $"Столик {Table:00}";
    public string TotalText => $"{Total} ₴";
    public string PaymentText => Status == "Відкрито" ? "Очікує оплати" : Payment;
}

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(List<SavedOrder>))]
internal partial class OrderJsonContext : JsonSerializerContext;

