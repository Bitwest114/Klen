using System.Collections.ObjectModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace VillaKlen.ViewModels;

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

public partial class MainViewModel : ObservableObject
{
    private readonly List<Product> menu = new()
    {
        // Ціни кави з меню Villa Klen.
        new("Еспресо", "Кава", 50, "espresso"),
        new("Допіо", "Кава", 60, "doppio"),
        new("Американо", "Кава", 50, "americano"),
        new("Американо з молоком", "Кава", 55, ""),
        new("Капучино", "Кава", 70, "cappuccino"),
        new("Раф", "Кава", 75, "raf"),
        new("Флет вайт", "Кава", 75, "flat-white"),
        new("Лате", "Кава", 70, "latte"),
        new("Айс-лате", "Кава", 70, "iced-latte"),
        new("Бамблбі", "Кава", 70, ""),
        new("Глясе", "Кава", 80, "glace"),
        new("М'ятний чай", "Чай", 65, "mint-tea"),
        new("Чорний чай", "Чай", 60, "black-tea"),
        new("Чизкейк", "Десерти", 110, "cheesecake"),
        new("Брауні", "Десерти", 95, "brownie")
    };
    public ObservableCollection<Product> Products { get; } = new();
    public ObservableCollection<CartItem> Cart { get; } = new();
    public ObservableCollection<SavedOrder> Orders { get; } = new();
    public int[] Tables { get; } = new[] { 1, 2, 3, 4, 5, 6 };
    [ObservableProperty] private int table = 3;
    [ObservableProperty] private string category = "Кава";
    [ObservableProperty] private string page = "login";
    [ObservableProperty] private string notice = "";
    [ObservableProperty] private string password = "";
    [ObservableProperty] private string employee = "";
    [ObservableProperty] private string payment = "";
    [ObservableProperty] private SavedOrder? selectedCheck;
    [ObservableProperty] private string searchText = "";
    public bool HasSearch => !string.IsNullOrWhiteSpace(SearchText);
    public bool NoResults => Products.Count == 0;
    public bool IsLogin => Page == "login";
    public bool IsStats => Page == "stats";
    public bool IsChecks => Page == "checks";
    public bool IsCheckout => Page == "checkout";
    public bool IsMenu => Page == "menu";
    public bool IsCart => Page == "cart";
    public bool IsTables => Page == "tables";
    public bool IsHistory => Page == "history";
    public bool CoffeeSelected => !HasSearch && Category == "Кава";
    public bool TeaSelected => !HasSearch && Category == "Чай";
    public bool DessertsSelected => !HasSearch && Category == "Десерти";
    public string TableText => Table == 0 ? "З собою" : $"Столик {Table:00}";
    public int Count => Cart.Sum(x => x.Quantity);
    public int Total => Cart.Sum(x => x.Product.Price * x.Quantity);
    public string TotalText => $"{Total} ₴";
    public string CartLabel => $"Кошик · {Count}";
    public bool HasItems => Count > 0;
    public bool IsEmpty => Count == 0;
    public bool HasNotice => !string.IsNullOrEmpty(Notice);
    public bool HasOrders => Orders.Count > 0;
    public bool CashSelected => Payment == "Готівка";
    public bool CardSelected => Payment == "Картка";
    public bool CanSave => HasItems && !string.IsNullOrEmpty(Employee);
    public bool CanClose => SelectedCheck != null && (CashSelected || CardSelected);
    public IEnumerable<SavedOrder> OpenChecks => Orders.Where(o => o.Status == "Відкрито");
    public bool HasOpenChecks => OpenChecks.Any();
    public IEnumerable<SavedOrder> TodayOrders => Orders.Where(o => o.Status == "Закрито" && (o.ClosedAt ?? o.Created).Date == DateTime.Today);
    public string TodayCount => TodayOrders.Count().ToString();
    public string TodayTotal => $"{TodayOrders.Sum(o => o.Total)} ₴";
    public string TodayAverage => $"{(TodayOrders.Any() ? TodayOrders.Average(o => o.Total) : 0):0} ₴";
    public string TodayCash => $"{TodayOrders.Where(o => o.Payment == "Готівка").Sum(o => o.Total)} ₴";
    public string TodayCard => $"{TodayOrders.Where(o => o.Payment == "Картка").Sum(o => o.Total)} ₴";
    public string MyTodayCount => TodayOrders.Count(o => o.Waiter == Employee).ToString();
    public MainViewModel()
    {
        ShowCategory("Кава");
        try
        {
            var json = OrderStorage.Read();
            if (!string.IsNullOrEmpty(json))
                foreach (var order in JsonSerializer.Deserialize(json, OrderJsonContext.Default.ListSavedOrder) ?? new())
                    Orders.Add(order);
        }
        catch (Exception) { Notice = "Не вдалося прочитати історію замовлень."; }
    }
    partial void OnPageChanged(string value)
    {
        OnPropertyChanged(nameof(IsMenu)); OnPropertyChanged(nameof(IsCart));
        OnPropertyChanged(nameof(IsTables)); OnPropertyChanged(nameof(IsHistory));
        OnPropertyChanged(nameof(IsLogin)); OnPropertyChanged(nameof(IsStats));
        OnPropertyChanged(nameof(IsChecks)); OnPropertyChanged(nameof(IsCheckout));
    }
    partial void OnCategoryChanged(string value)
    {
        OnPropertyChanged(nameof(CoffeeSelected)); OnPropertyChanged(nameof(TeaSelected));
        OnPropertyChanged(nameof(DessertsSelected));
    }
    partial void OnTableChanged(int value) => OnPropertyChanged(nameof(TableText));
    partial void OnNoticeChanged(string value) => OnPropertyChanged(nameof(HasNotice));
    partial void OnSearchTextChanged(string value)
    {
        RefreshProducts();
        OnPropertyChanged(nameof(HasSearch));
        OnPropertyChanged(nameof(CoffeeSelected)); OnPropertyChanged(nameof(TeaSelected));
        OnPropertyChanged(nameof(DessertsSelected));
    }
    partial void OnPaymentChanged(string value)
    {
        OnPropertyChanged(nameof(CashSelected)); OnPropertyChanged(nameof(CardSelected));
        OnPropertyChanged(nameof(CanClose));
    }
    partial void OnSelectedCheckChanged(SavedOrder? value) => OnPropertyChanged(nameof(CanClose));
    private void RefreshChecks()
    {
        OnPropertyChanged(nameof(OpenChecks)); OnPropertyChanged(nameof(HasOpenChecks));
        OnPropertyChanged(nameof(HasOrders)); RefreshStatistics();
    }
    private void RefreshStatistics()
    {
        OnPropertyChanged(nameof(TodayCount)); OnPropertyChanged(nameof(TodayTotal));
        OnPropertyChanged(nameof(TodayAverage)); OnPropertyChanged(nameof(TodayCash));
        OnPropertyChanged(nameof(TodayCard)); OnPropertyChanged(nameof(MyTodayCount));
    }
    private void RefreshCart()
    {
        OnPropertyChanged(nameof(Count)); OnPropertyChanged(nameof(TotalText));
        OnPropertyChanged(nameof(CartLabel)); OnPropertyChanged(nameof(HasItems));
        OnPropertyChanged(nameof(IsEmpty));
        OnPropertyChanged(nameof(CanSave));
    }
    // Навчальні коди. У робочій системі перевірку виконує сервер.
    [RelayCommand] private void Login()
    {
        var name = Password.Trim() switch
        {
            "5555520" => "Максим · бармен",
            "1234" => "Олена · касир-офіціант",
            _ => ""
        };
        Password = "";
        if (name.Length == 0) { Notice = "Невірний код працівника."; return; }
        Employee = name;
        Payment = "";
        Notice = "";
        Page = "menu";
        OnPropertyChanged(nameof(CanSave));
        RefreshStatistics();
    }
    [RelayCommand] private void Logout()
    {
        if (HasItems) { Notice = "Спочатку збережи або очисти кошик."; return; }
        Employee = ""; Password = ""; Payment = ""; Notice = ""; Page = "login";
        OnPropertyChanged(nameof(CanSave));
    }
    [RelayCommand] private void SelectPayment(string method) => Payment = method;
    [RelayCommand] private void OpenStats() { RefreshStatistics(); Page = "stats"; Notice = ""; }
    [RelayCommand] private void OpenChecksPage() { Page = "checks"; Notice = ""; }
    [RelayCommand] private void OpenCheck(SavedOrder order)
    {
        SelectedCheck = order; Payment = ""; Notice = ""; Page = "checkout";
    }
    [RelayCommand] private void CancelCheckout()
    {
        SelectedCheck = null; Payment = ""; Notice = ""; Page = "checks";
    }
    [RelayCommand] private void ShowCategory(string name)
    {
        Category = name;
        SearchText = "";
        RefreshProducts();
        Notice = "";
    }
    private void RefreshProducts()
    {
        Products.Clear();
        var query = (SearchText ?? "").Trim().Replace("'", "").Replace("’", "");
        foreach (var product in menu.Where(p => query.Length > 0
            ? p.Name.Replace("'", "").Replace("’", "").Contains(query, StringComparison.CurrentCultureIgnoreCase)
            : p.Category == Category))
            Products.Add(product);
        OnPropertyChanged(nameof(NoResults));
    }
    [RelayCommand] private void ClearSearch() => SearchText = "";
    [RelayCommand] private void Add(Product product)
    {
        var item = Cart.FirstOrDefault(x => x.Product == product);
        if (item == null) Cart.Add(new CartItem(product)); else item.Quantity++;
        Notice = "";
        RefreshCart();
    }
    [RelayCommand] private void Remove(CartItem item)
    {
        if (item.Quantity <= 1) Cart.Remove(item); else item.Quantity--;
        RefreshCart();
    }
    [RelayCommand] private void AddItem(CartItem item) { item.Quantity++; RefreshCart(); }
    [RelayCommand] private void OpenCart() { Page = "cart"; Notice = ""; }
    [RelayCommand] private void OpenTables()
    {
        if (HasItems)
        {
            Notice = "Спочатку збережи або очисти поточний кошик.";
            return;
        }
        Page = "tables"; Notice = "";
    }
    [RelayCommand] private void ClearCart() { Cart.Clear(); Payment = ""; RefreshCart(); Notice = ""; }
    [RelayCommand] private void OpenHistory() { Page = "history"; Notice = ""; }
    [RelayCommand] private void Back() { Page = "menu"; Notice = ""; }
    [RelayCommand] private void SelectTable(int number) { Table = number; Page = "menu"; }
    [RelayCommand] private void SelectTakeaway() { Table = 0; Page = "menu"; }
    [RelayCommand] private void SaveOrder()
    {
        if (!CanSave) return;
        var items = string.Join(", ", Cart.Select(x => $"{x.Name} × {x.Quantity}"));
        var existing = Table == 0 ? null : OpenChecks.FirstOrDefault(o => o.Table == Table);
        var order = existing == null
            ? new SavedOrder(Table, items, Total, DateTime.Now, Employee, "", "Відкрито", null, Guid.NewGuid())
            : existing with { Items = existing.Items + ", " + items, Total = existing.Total + Total };
        var updated = Orders.ToList();
        if (existing == null) updated.Insert(0, order);
        else updated[updated.IndexOf(existing)] = order;
        try
        {
            OrderStorage.Write(JsonSerializer.Serialize(updated, OrderJsonContext.Default.ListSavedOrder));
            if (existing == null) Orders.Insert(0, order);
            else Orders[Orders.IndexOf(existing)] = order;
            Cart.Clear(); Payment = ""; RefreshCart(); RefreshStatistics();
            RefreshChecks();
            Page = "menu";
            Notice = $"Чек збережено · {TableText}";
        }
        catch (Exception) { Notice = "Не вдалося зберегти. Спробуй ще раз."; }
    }
    [RelayCommand] private void CloseCheck()
    {
        if (!CanClose || SelectedCheck == null) return;
        var index = Orders.IndexOf(SelectedCheck);
        if (index < 0 || Orders[index].Status != "Відкрито") { Notice = "Чек уже закрито."; return; }
        var closed = SelectedCheck with { Status = "Закрито", Payment = Payment, ClosedAt = DateTime.Now };
        var updated = Orders.ToList();
        updated[index] = closed;
        try
        {
            OrderStorage.Write(JsonSerializer.Serialize(updated, OrderJsonContext.Default.ListSavedOrder));
            Orders[index] = closed;
            SelectedCheck = null; Payment = ""; RefreshChecks();
            Page = "checks"; Notice = "Чек закрито.";
        }
        catch (Exception) { Notice = "Не вдалося закрити чек. Спробуй ще раз."; }
    }
}
