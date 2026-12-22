using System.Collections.ObjectModel;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Coffein.ViewModels;

public partial class MainViewModel : ObservableObject
{
    public ObservableCollection<Product> Products { get; } = new();
    public ObservableCollection<CartItem> Cart { get; } = new();
    public ObservableCollection<SavedOrder> Orders { get; } = new();
    public ObservableCollection<AdminProduct> AdminProducts { get; } = new();
    private SavedOrder? addingToCheck;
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
    public bool IsAdmin => Employee == "Максим · бармен";
    public bool IsAdminPage => Page == "admin";
    public bool IsKitchen => Page == "kitchen";
    public IEnumerable<KitchenJob> KitchenJobs => Orders.SelectMany(o =>
        (o.KitchenTickets ?? new()).Where(t => !t.Ready).Select(t => new KitchenJob(o, t)));
    public bool HasKitchenJobs => KitchenJobs.Any();
    public bool CanSendKitchen => SelectedCheck?.HasPendingKitchen == true;
    public bool CanPrintBill => SelectedCheck != null && !SelectedCheck.HasPendingKitchen;
    public string KitchenStatus => SelectedCheck?.KitchenText ?? "";
    public string BillStatus => SelectedCheck?.BillText ?? "";
    public bool IsAddingToCheck => addingToCheck != null;
    public bool IsLogin => Page == "login";
    public bool IsDashboard => Page == "dashboard";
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
    public bool CanClose => CanPrintBill && (CashSelected || CardSelected);
    public IEnumerable<SavedOrder> OpenChecks => Orders.Where(o => o.Status == "Відкрито");
    public bool HasOpenChecks => OpenChecks.Any();
    public string OpenChecksCount => OpenChecks.Count().ToString();
    public IEnumerable<SavedOrder> TodayOrders => Orders.Where(o => o.Status == "Закрито" && (o.ClosedAt ?? o.Created).Date == DateTime.Today);
    public bool HasNoTodayOrders => !TodayOrders.Any();
    public string TodayCount => TodayOrders.Count().ToString();
    public string TodayTotal => $"{TodayOrders.Sum(o => o.Total)} ₴";
    public string TodayAverage => $"{(TodayOrders.Any() ? TodayOrders.Average(o => o.Total) : 0):0} ₴";
    public string TodayCash => $"{TodayOrders.Where(o => o.Payment == "Готівка").Sum(o => o.Total)} ₴";
    public string TodayCard => $"{TodayOrders.Where(o => o.Payment == "Картка").Sum(o => o.Total)} ₴";
    public string MyTodayCount => TodayOrders.Count(o => o.Waiter == Employee).ToString();
    public MainViewModel()
    {
        LoadPrices();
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
        OnPropertyChanged(nameof(IsLogin)); OnPropertyChanged(nameof(IsDashboard)); OnPropertyChanged(nameof(IsStats));
        OnPropertyChanged(nameof(IsChecks)); OnPropertyChanged(nameof(IsCheckout));
        OnPropertyChanged(nameof(IsAdminPage)); OnPropertyChanged(nameof(IsKitchen));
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
    partial void OnSelectedCheckChanged(SavedOrder? value)
    {
        OnPropertyChanged(nameof(CanClose)); OnPropertyChanged(nameof(CanSendKitchen));
        OnPropertyChanged(nameof(CanPrintBill)); OnPropertyChanged(nameof(KitchenStatus));
        OnPropertyChanged(nameof(BillStatus));
    }
    private void RefreshChecks()
    {
        OnPropertyChanged(nameof(OpenChecks)); OnPropertyChanged(nameof(HasOpenChecks));
        OnPropertyChanged(nameof(OpenChecksCount));
        OnPropertyChanged(nameof(HasOrders)); OnPropertyChanged(nameof(KitchenJobs));
        OnPropertyChanged(nameof(HasKitchenJobs)); RefreshStatistics();
    }
    private void RefreshStatistics()
    {
        OnPropertyChanged(nameof(TodayOrders)); OnPropertyChanged(nameof(HasNoTodayOrders));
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
        OnPropertyChanged(nameof(IsAdmin));
        Payment = "";
        Notice = "";
        Page = "dashboard";
        OnPropertyChanged(nameof(CanSave));
        RefreshStatistics();
    }
    [RelayCommand] private void Logout()
    {
        if (HasItems) { Notice = "Спочатку збережи або очисти кошик."; return; }
        SetAddingToCheck(null);
        Employee = ""; OnPropertyChanged(nameof(IsAdmin)); Password = ""; Payment = ""; Notice = ""; Page = "login";
        OnPropertyChanged(nameof(CanSave));
    }
    [RelayCommand] private void SelectPayment(string method) => Payment = method;
    [RelayCommand] private void OpenDashboard() { Page = "dashboard"; Notice = ""; }
    [RelayCommand] private void NewOrder() { if (!HasItems) SetAddingToCheck(null); Page = HasItems ? "menu" : "tables"; Notice = ""; }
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
        foreach (var product in MenuData.Items.Where(p => query.Length > 0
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
    [RelayCommand] private void Back()
    {
        Page = Page switch
        {
            "stats" or "checks" or "admin" or "kitchen" => "dashboard",
            "history" => "checks",
            "tables" => "dashboard",
            _ => "menu"
        };
        Notice = "";
    }
    [RelayCommand] private void SelectTable(int number) { SetAddingToCheck(null); Table = number; Page = "menu"; }
    [RelayCommand] private void SelectTakeaway() { SetAddingToCheck(null); Table = 0; Page = "menu"; }
    [RelayCommand] private void SaveOrder()
    {
        if (!CanSave) return;
        var items = string.Join(", ", Cart.Select(x => x.OrderText));
        if (addingToCheck != null && !OpenChecks.Contains(addingToCheck))
        { Notice = "Цей чек уже закрито. Повернись до списку чеків."; return; }
        var existing = addingToCheck ?? (Table == 0 ? null : OpenChecks.FirstOrDefault(o => o.Table == Table));
        var order = existing == null
            ? new SavedOrder(Table, items, Total, DateTime.Now, Employee, "", "Відкрито", null, Guid.NewGuid())
            : existing with { Items = existing.Items + ", " + items, Total = existing.Total + Total };
        order = order with
        {
            PendingKitchen = string.IsNullOrWhiteSpace(existing?.PendingKitchen)
                ? items : existing.PendingKitchen + ", " + items,
            BillPrintedAt = null,
            ReceiptLines = (existing?.ReceiptLines ?? (existing == null
                ? new List<string>() : new List<string> { existing.Items }))
                .Concat(Cart.Select(x => $"{x.OrderText} — {x.Product.Price * x.Quantity} ₴")).ToList()
        };
        var updated = Orders.ToList();
        if (existing == null) updated.Insert(0, order);
        else updated[updated.IndexOf(existing)] = order;
        try
        {
            OrderStorage.Write(JsonSerializer.Serialize(updated, OrderJsonContext.Default.ListSavedOrder));
            if (existing == null) Orders.Insert(0, order);
            else Orders[Orders.IndexOf(existing)] = order;
            Cart.Clear(); SetAddingToCheck(null); Payment = ""; RefreshCart(); RefreshStatistics();
            RefreshChecks();
            SelectedCheck = order; Page = "checkout";
            Notice = $"Замовлення збережено · {TableText}";
        }
        catch (Exception) { Notice = "Не вдалося зберегти. Спробуй ще раз."; }
    }
    private void SetAddingToCheck(SavedOrder? order)
    {
        addingToCheck = order;
        OnPropertyChanged(nameof(IsAddingToCheck));
    }
    [RelayCommand] private void AddToCheck()
    {
        if (SelectedCheck == null || !OpenChecks.Contains(SelectedCheck)) return;
        if (HasItems) { Notice = "Спочатку збережи або очисти поточний кошик."; return; }
        Table = SelectedCheck.Table;
        SetAddingToCheck(SelectedCheck);
        SelectedCheck = null; Payment = ""; Notice = "";
        Page = "menu";
    }
    private void LoadPrices()
    {
        try
        {
            var prices = MenuPriceStorage.Read();
            for (var i = 0; i < MenuData.Items.Count; i++)
            {
                var product = MenuData.Items[i];
                if (prices.TryGetValue(product.ImageName, out var price) && price > 0)
                    MenuData.Items[i] = product with { Price = price };
            }
        }
        catch (Exception) { Notice = "Не вдалося прочитати збережені ціни."; }
    }
    [RelayCommand] private void OpenAdmin()
    {
        if (!IsAdmin) return;
        AdminProducts.Clear();
        foreach (var product in MenuData.Items) AdminProducts.Add(new AdminProduct(product));
        Notice = ""; Page = "admin";
    }
    [RelayCommand] private void SavePrice(AdminProduct item)
    {
        if (!IsAdmin) return;
        if (HasItems) { Notice = "Спочатку збережи або очисти кошик."; return; }
        if (!int.TryParse(item.PriceInput, out var price) || price < 1 || price > 100000)
        { Notice = "Введи цілу ціну від 1 до 100000 ₴."; return; }
        var index = MenuData.Items.FindIndex(p => p.ImageName == item.ImageName);
        if (index < 0) return;
        var prices = MenuData.Items.ToDictionary(p => p.ImageName, p => p.Price);
        prices[item.ImageName] = price;
        try
        {
            MenuPriceStorage.Write(prices);
            MenuData.Items[index] = MenuData.Items[index] with { Price = price };
            RefreshProducts();
            Notice = $"Ціну оновлено · {item.Name}";
        }
        catch (Exception) { Notice = "Не вдалося зберегти ціну."; }
    }
    [RelayCommand] private void OpenKitchen()
    {
        if (string.IsNullOrEmpty(Employee)) return;
        OnPropertyChanged(nameof(KitchenJobs)); OnPropertyChanged(nameof(HasKitchenJobs));
        Notice = ""; Page = "kitchen";
    }
    private bool ReplaceOrder(SavedOrder original, SavedOrder replacement)
    {
        var index = Orders.IndexOf(original);
        if (index < 0) { Notice = "Чек не знайдено."; return false; }
        var updated = Orders.ToList();
        updated[index] = replacement;
        try
        {
            OrderStorage.Write(JsonSerializer.Serialize(updated, OrderJsonContext.Default.ListSavedOrder));
            Orders[index] = replacement;
            if (SelectedCheck == original) SelectedCheck = replacement;
            RefreshChecks();
            return true;
        }
        catch (Exception) { Notice = "Не вдалося зберегти зміни."; return false; }
    }
    [RelayCommand] private void SendKitchen()
    {
        if (!CanSendKitchen || SelectedCheck == null) return;
        var tickets = (SelectedCheck.KitchenTickets ?? new()).ToList();
        tickets.Add(new KitchenTicket(Guid.NewGuid(), SelectedCheck.PendingKitchen, DateTime.Now));
        var updated = SelectedCheck with { PendingKitchen = "", KitchenTickets = tickets };
        if (ReplaceOrder(SelectedCheck, updated)) Notice = "Позиції передано на кухню.";
    }
    [RelayCommand] private void MarkReady(KitchenJob job)
    {
        var order = Orders.FirstOrDefault(o => o.KitchenTickets?.Any(t => t.Id == job.Ticket.Id) == true);
        if (order?.KitchenTickets == null) return;
        var tickets = order.KitchenTickets.Select(t =>
            t.Id == job.Ticket.Id ? t with { Ready = true } : t).ToList();
        if (ReplaceOrder(order, order with { KitchenTickets = tickets }))
            Notice = "Замовлення готове.";
    }
    [RelayCommand] private void PrintBill()
    {
        if (!CanPrintBill || SelectedCheck == null) return;
        try
        {
            if (!ReceiptPrinter.Print(SelectedCheck)) return;
            if (ReplaceOrder(SelectedCheck, SelectedCheck with { BillPrintedAt = DateTime.Now }))
                Notice = "Рахунок передано на друк.";
        }
        catch (Exception) { Notice = "Не вдалося надрукувати рахунок. Перевір принтер."; }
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
