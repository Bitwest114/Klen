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
    [ObservableProperty] private string comment = "";
    public string Name => Product.Name;
    public string OrderText => $"{Name} × {Quantity}" + (string.IsNullOrWhiteSpace(Comment) ? "" : $" ({Comment.Trim()})");
    public string TotalText => $"{Product.Price * Quantity} ₴";
    public CartItem(Product product) => Product = product;
    partial void OnQuantityChanged(int value) { OnPropertyChanged(nameof(TotalText)); OnPropertyChanged(nameof(OrderText)); }
}

public record SavedOrder(int Table, string Items, int Total, DateTime Created,
    string Waiter = "—", string Payment = "—", string Status = "Закрито",
    DateTime? ClosedAt = null, Guid Id = default, string PendingKitchen = "",
    List<KitchenTicket>? KitchenTickets = null, DateTime? BillPrintedAt = null,
    List<string>? ReceiptLines = null)
{
    public string TimeText => (ClosedAt ?? Created).ToString("HH:mm");
    public string TableText => Table == 0 ? "З собою" : $"Столик {Table:00}";
    public string TotalText => $"{Total} ₴";
    public string PaymentText => Status == "Відкрито" ? "Очікує оплати" : Payment;
    public bool HasPendingKitchen => !string.IsNullOrWhiteSpace(PendingKitchen);
    public string KitchenText => HasPendingKitchen ? "Є позиції для виготовлення" : "Передано на виготовлення";
    public string BillText => BillPrintedAt.HasValue ? "Чек передано на друк" : "Чек ще не друкували";
    public string ReceiptText => ReceiptLines == null ? Items : string.Join(Environment.NewLine, ReceiptLines);
}

public record ShiftRecord(DateTime StartedAt, DateTime? ClosedAt = null, string ClosedBy = "",
    int Count = 0, int Total = 0, int Cash = 0, int Card = 0);

public record KitchenTicket(Guid Id, string Items, DateTime SentAt, bool Ready = false);
public record KitchenJob(SavedOrder Order, KitchenTicket Ticket)
{
    public string TableText => Order.TableText;
    public string Items => Ticket.Items;
    public string TimeText => Ticket.SentAt.ToString("HH:mm");
}

public partial class AdminProduct : ObservableObject
{
    public string ImageName { get; }
    public string Name { get; }
    public string Category { get; }
    [ObservableProperty] private string priceInput;
    public AdminProduct(Product product)
    {
        ImageName = product.ImageName; Name = product.Name; Category = product.Category;
        priceInput = product.Price.ToString();
    }
}

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(List<SavedOrder>))]
[JsonSerializable(typeof(Dictionary<string, int>))]
[JsonSerializable(typeof(List<ShiftRecord>))]
internal partial class OrderJsonContext : JsonSerializerContext;

