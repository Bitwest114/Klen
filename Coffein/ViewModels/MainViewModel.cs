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
    public ObservableCollection<GuestTableLink> GuestTableLinks { get; } = new();
    public bool HasGuestTableLinks => GuestTableLinks.Count > 0;
    [ObservableProperty] private string guestMenuStatus = "Гостьове меню запускається…";
    public bool IsGuestLinks => Page == "guest-links";
    private SavedOrder? addingToCheck;
    private string checkoutReturnPage = "checks";
    private string statsReturnPage = "dashboard";
    private List<ShiftRecord> shifts = new() { new ShiftRecord(DateTime.Today) };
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
    public bool IsAdminPrices => Page == "admin-prices";
    public bool IsAdminShift => Page == "admin-shift";
    public bool IsAdminReports => Page == "admin-reports";
    [ObservableProperty] private DateTime reportDate = DateTime.Today;
    public string ReportDateText => ReportDate.ToString("dd.MM.yyyy");
    public bool CanNextReportDay => ReportDate.Date < DateTime.Today;
    private IEnumerable<SavedOrder> ReportDayOrders => Orders.Where(o => o.Status == "Закрито"
        && (o.ClosedAt ?? o.Created).Date == ReportDate.Date);
    public string ReportDayTotal => $"{ReportDayOrders.Sum(o => o.Total)} ₴";
    public string ReportDayCash => $"{ReportDayOrders.Where(o => o.Payment == "Готівка").Sum(o => o.Total)} ₴";
    public string ReportDayCard => $"{ReportDayOrders.Where(o => o.Payment == "Картка").Sum(o => o.Total)} ₴";
    public string ReportDayCount => ReportDayOrders.Count().ToString();
    public IEnumerable<ShiftReportRow> ShiftReports => shifts
        .Where(s => s.ClosedAt?.Date == ReportDate.Date)
        .OrderByDescending(s => s.ClosedAt).Select(s => new ShiftReportRow(s));
    public bool HasShiftReports => ShiftReports.Any();
    public string ShiftReportNumber => CurrentShift.ReportNumber > 0
        ? $"Звіт №{CurrentShift.ReportNumber:0000}" : "Номер після закриття";
    public bool IsOpenReceipt => SelectedCheck?.Status == "Відкрито";
    public bool IsClosedReceipt => SelectedCheck?.Status == "Закрито";
    public ShiftRecord CurrentShift => shifts[^1];
    public bool ShiftOpen => CurrentShift.ClosedAt == null;
    public string ShiftStatus => ShiftOpen ? "Зміна відкрита" : "Зміна закрита";
    public string ShiftStarted => CurrentShift.StartedAt.ToString("dd.MM.yyyy HH:mm");
    private IEnumerable<SavedOrder> ShiftOrders => Orders.Where(o => o.Status == "Закрито"
        && (o.ClosedAt ?? o.Created) >= CurrentShift.StartedAt
        && (CurrentShift.ClosedAt == null || (o.ClosedAt ?? o.Created) <= CurrentShift.ClosedAt));
    public string ShiftTotal => $"{(ShiftOpen ? ShiftOrders.Sum(o => o.Total) : CurrentShift.Total)} ₴";
    public string DashboardShiftTotal => ShiftOpen ? ShiftTotal : "0 ₴";
    public string ShiftCount => (ShiftOpen ? ShiftOrders.Count() : CurrentShift.Count).ToString();
    public string ShiftCash => $"{(ShiftOpen ? ShiftOrders.Where(o => o.Payment == "Готівка").Sum(o => o.Total) : CurrentShift.Cash)} ₴";
    public string ShiftCard => $"{(ShiftOpen ? ShiftOrders.Where(o => o.Payment == "Картка").Sum(o => o.Total) : CurrentShift.Card)} ₴";
    public bool CanCloseShift => IsAdmin && ShiftOpen && !HasOpenChecks && !HasItems;
    [ObservableProperty] private bool confirmShiftClose;
    [ObservableProperty] private bool showClosed;
    public bool ShowOpen => !ShowClosed;
    public IEnumerable<SavedOrder> VisibleChecks => Orders.Where(o => o.Status == (ShowClosed ? "Закрито" : "Відкрито"));
    public bool HasVisibleChecks => VisibleChecks.Any();
    public bool IsKitchen => Page == "kitchen";
    public IEnumerable<KitchenJob> KitchenJobs => Orders.SelectMany(o =>
        (o.KitchenTickets ?? new()).Where(t => !t.Ready).Select(t => new KitchenJob(o, t)));
    public bool HasKitchenJobs => KitchenJobs.Any();
    public bool CanSendKitchen => IsOpenReceipt && SelectedCheck?.HasPendingKitchen == true;
    public string KitchenStatus => SelectedCheck?.KitchenText ?? "";
    public bool CanViewBill => SelectedCheck != null;
    public string BillPayment => CashSelected || CardSelected ? Payment : "Не обрано";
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
    public bool CanSave => HasItems && !string.IsNullOrEmpty(Employee) && ShiftOpen;
    public bool CanClose => IsOpenReceipt && SelectedCheck?.HasPendingKitchen == false && (CashSelected || CardSelected);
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
        try
        {
            var savedShifts = ShiftStorage.Read();
            if (savedShifts.Count > 0)
            {
                var number = savedShifts.Max(s => s.ReportNumber);
                var migrated = false;
                for (var i = 0; i < savedShifts.Count; i++)
                {
                    if (savedShifts[i].ClosedAt != null && savedShifts[i].ReportNumber == 0)
                    {
                        savedShifts[i] = savedShifts[i] with { ReportNumber = ++number };
                        migrated = true;
                    }
                }
                shifts = savedShifts;
                if (migrated) ShiftStorage.Write(shifts);
            }
            else ShiftStorage.Write(shifts);
        }
        catch (Exception) { Notice = "Не вдалося прочитати дані зміни."; }
    }
    partial void OnPageChanged(string value)
    {
        OnPropertyChanged(nameof(IsMenu)); OnPropertyChanged(nameof(IsCart));
        OnPropertyChanged(nameof(IsTables)); OnPropertyChanged(nameof(IsHistory));
        OnPropertyChanged(nameof(IsLogin)); OnPropertyChanged(nameof(IsDashboard)); OnPropertyChanged(nameof(IsStats));
        OnPropertyChanged(nameof(IsChecks)); OnPropertyChanged(nameof(IsCheckout));
        OnPropertyChanged(nameof(IsAdminPage)); OnPropertyChanged(nameof(IsKitchen));
        OnPropertyChanged(nameof(IsAdminPrices)); OnPropertyChanged(nameof(IsAdminShift));
        OnPropertyChanged(nameof(IsAdminReports)); OnPropertyChanged(nameof(IsGuestLinks));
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
        OnPropertyChanged(nameof(CanClose)); OnPropertyChanged(nameof(BillPayment));
    }
    partial void OnSelectedCheckChanged(SavedOrder? value)
    {
        OnPropertyChanged(nameof(CanClose)); OnPropertyChanged(nameof(CanSendKitchen));
        OnPropertyChanged(nameof(KitchenStatus)); OnPropertyChanged(nameof(IsOpenReceipt));
        OnPropertyChanged(nameof(IsClosedReceipt)); OnPropertyChanged(nameof(CanViewBill));
    }
    partial void OnShowClosedChanged(bool value)
    {
        OnPropertyChanged(nameof(ShowOpen)); RefreshVisibleChecks();
    }
    private void RefreshVisibleChecks()
    {
        OnPropertyChanged(nameof(VisibleChecks)); OnPropertyChanged(nameof(HasVisibleChecks));
    }
    partial void OnReportDateChanged(DateTime value) => RefreshReports();
    private void RefreshReports()
    {
        OnPropertyChanged(nameof(ReportDateText)); OnPropertyChanged(nameof(CanNextReportDay));
        OnPropertyChanged(nameof(ReportDayTotal));
        OnPropertyChanged(nameof(ReportDayCash)); OnPropertyChanged(nameof(ReportDayCard));
        OnPropertyChanged(nameof(ReportDayCount)); OnPropertyChanged(nameof(ShiftReports));
        OnPropertyChanged(nameof(HasShiftReports)); OnPropertyChanged(nameof(ShiftReportNumber));
    }
    private void RefreshShift()
    {
        OnPropertyChanged(nameof(CurrentShift)); OnPropertyChanged(nameof(ShiftOpen));
        OnPropertyChanged(nameof(ShiftStatus)); OnPropertyChanged(nameof(ShiftStarted));
        OnPropertyChanged(nameof(ShiftTotal)); OnPropertyChanged(nameof(DashboardShiftTotal));
        OnPropertyChanged(nameof(ShiftCount));
        OnPropertyChanged(nameof(ShiftCash)); OnPropertyChanged(nameof(ShiftCard));
        OnPropertyChanged(nameof(CanCloseShift)); OnPropertyChanged(nameof(CanSave)); RefreshReports();
    }
    private void RefreshChecks()
    {
        OnPropertyChanged(nameof(OpenChecks)); OnPropertyChanged(nameof(HasOpenChecks));
        OnPropertyChanged(nameof(OpenChecksCount));
        OnPropertyChanged(nameof(HasOrders)); OnPropertyChanged(nameof(KitchenJobs));
        OnPropertyChanged(nameof(HasKitchenJobs)); RefreshVisibleChecks(); RefreshShift(); RefreshStatistics();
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
        OnPropertyChanged(nameof(CanSave)); OnPropertyChanged(nameof(CanCloseShift));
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
        RefreshShift(); RefreshStatistics();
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
    [RelayCommand] private void NewOrder()
    {
        if (!ShiftOpen) { Notice = "Зміна закрита. Максим може відкрити нову в адмінпанелі."; return; }
        if (!HasItems) SetAddingToCheck(null);
        Page = HasItems ? "menu" : "tables"; Notice = "";
    }
    [RelayCommand] private void OpenStats() { statsReturnPage = Page; RefreshStatistics(); Page = "stats"; Notice = ""; }
    [RelayCommand] private void OpenChecksPage() { ShowClosed = false; Page = "checks"; Notice = ""; }
    [RelayCommand] private void ShowOpenChecks() => ShowClosed = false;
    [RelayCommand] private void ShowClosedChecks() => ShowClosed = true;
    [RelayCommand] private void OpenCheck(SavedOrder order)
    {
        checkoutReturnPage = Page;
        SelectedCheck = order;
        Payment = order.Payment is "Готівка" or "Картка" ? order.Payment : "";
        Notice = ""; Page = "checkout";
    }
    [RelayCommand] private void CancelCheckout()
    {
        ShowClosed = IsClosedReceipt;
        SelectedCheck = null; Payment = ""; Notice = ""; Page = checkoutReturnPage;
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
    [RelayCommand] private void OpenHistory() { ShowClosed = true; Page = "checks"; Notice = ""; }
    [RelayCommand] private void Back()
    {
        Page = Page switch
        {
            "admin-prices" or "admin-shift" or "admin-reports" => "admin",
            "stats" => statsReturnPage,
            "guest-links" => "dashboard",
            "checks" or "admin" or "kitchen" or "menu" => "dashboard",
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
        if (!CanSave) { Notice = "Відкрий зміну перед збереженням замовлення."; return; }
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
            checkoutReturnPage = "dashboard";
            ShowClosed = false; SelectedCheck = order; Page = "checkout";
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
        if (!ShiftOpen) { Notice = "Зміна закрита."; return; }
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
    [RelayCommand] private void OpenGuestLinks()
    {
        Notice = ""; Page = "guest-links";
    }
    public void SetGuestMenu(IEnumerable<GuestTableLink> links, string status)
    {
        GuestTableLinks.Clear();
        foreach (var link in links) GuestTableLinks.Add(link);
        OnPropertyChanged(nameof(HasGuestTableLinks));
        GuestMenuStatus = status;
    }
    public bool TryAddGuestOrder(int table, IReadOnlyList<GuestOrderItem> guestItems, out string message)
    {
        message = "Не вдалося надіслати замовлення.";
        if (table is < 0 or > 6) { message = "Невідомий столик."; return false; }
        if (!ShiftOpen) { message = "Зараз заклад не приймає замовлення."; return false; }
        if (guestItems.Count is < 1 or > 30) { message = "Перевір кількість позицій."; return false; }

        var lines = new List<string>();
        var total = 0;
        foreach (var item in guestItems)
        {
            var product = MenuData.Items.FirstOrDefault(p => p.ImageName == item.ImageName);
            if (product == null || item.Quantity is < 1 or > 20)
            { message = "У замовленні є невідома позиція."; return false; }
            var comment = new string((item.Comment ?? "").Where(ch => !char.IsControl(ch)).ToArray()).Trim();
            if (comment.Length > 160) comment = comment[..160];
            var lineTotal = checked(product.Price * item.Quantity);
            total = checked(total + lineTotal);
            var text = $"{product.Name} × {item.Quantity}";
            if (comment.Length > 0) text += $" ({comment})";
            lines.Add($"{text} — {lineTotal} ₴");
        }

        var existing = table == 0 ? null : OpenChecks.FirstOrDefault(order => order.Table == table);
        var joinedLines = existing?.ReceiptLines?.ToList()
            ?? (existing == null ? new List<string>() : new List<string> { existing.Items });
        joinedLines.AddRange(lines);
        var displayItems = string.Join(", ", lines);
        var pending = string.IsNullOrWhiteSpace(existing?.PendingKitchen)
            ? displayItems : existing.PendingKitchen + ", " + displayItems;
        var order = existing == null
            ? new SavedOrder(table, displayItems, total, DateTime.Now,
                table == 0 ? "Самовиніс · телефон" : "Гість · телефон",
                "", "Відкрито", null, Guid.NewGuid(), pending, new(), joinedLines)
            : existing with
            {
                Items = existing.Items + ", " + displayItems,
                Total = existing.Total + total,
                PendingKitchen = pending,
                ReceiptLines = joinedLines
            };

        var updated = Orders.ToList();
        if (existing == null) updated.Insert(0, order);
        else updated[updated.IndexOf(existing)] = order;
        try
        {
            OrderStorage.Write(JsonSerializer.Serialize(updated, OrderJsonContext.Default.ListSavedOrder));
            if (existing == null) Orders.Insert(0, order);
            else Orders[Orders.IndexOf(existing)] = order;
            if (SelectedCheck?.Id == order.Id) SelectedCheck = order;
            if (addingToCheck?.Id == order.Id) SetAddingToCheck(order);
            RefreshChecks();
            Notice = $"Гость надіслав замовлення · столик {table:00}";
            message = table == 0 ? "Замовлення на самовиніс передано."
                : $"Замовлення для столика {table:00} передано.";
            return true;
        }
        catch (Exception)
        {
            message = "Не вдалося зберегти. Спробуй ще раз.";
            return false;
        }
    }
    [RelayCommand] private void OpenAdmin()
    {
        if (!IsAdmin) return;
        Notice = ""; ConfirmShiftClose = false; Page = "admin";
    }
    [RelayCommand] private void OpenAdminPrices()
    {
        if (!IsAdmin) return;
        AdminProducts.Clear();
        foreach (var product in MenuData.Items) AdminProducts.Add(new AdminProduct(product));
        Notice = ""; Page = "admin-prices";
    }
    [RelayCommand] private void OpenAdminShift()
    {
        if (!IsAdmin) return;
        ConfirmShiftClose = false; Notice = ""; Page = "admin-shift"; RefreshShift();
    }
    [RelayCommand] private void OpenAdminReports()
    {
        if (!IsAdmin) return;
        ReportDate = DateTime.Today; RefreshReports(); Notice = ""; Page = "admin-reports";
    }
    [RelayCommand] private void PreviousReportDay() => ReportDate = ReportDate.AddDays(-1);
    [RelayCommand] private void NextReportDay()
    {
        if (ReportDate.Date < DateTime.Today) ReportDate = ReportDate.AddDays(1);
    }
    [RelayCommand] private void TodayReport() => ReportDate = DateTime.Today;
    [RelayCommand] private void RequestCloseShift()
    {
        if (CanCloseShift) ConfirmShiftClose = true;
    }
    [RelayCommand] private void CancelCloseShift() => ConfirmShiftClose = false;
    [RelayCommand] private void CloseShift()
    {
        if (!CanCloseShift || !ConfirmShiftClose) return;
        var now = DateTime.Now;
        var orders = ShiftOrders.ToList();
        var closed = CurrentShift with { ClosedAt = now, ClosedBy = Employee,
            ReportNumber = shifts.Max(s => s.ReportNumber) + 1, Count = orders.Count,
            Total = orders.Sum(o => o.Total), Cash = orders.Where(o => o.Payment == "Готівка").Sum(o => o.Total),
            Card = orders.Where(o => o.Payment == "Картка").Sum(o => o.Total) };
        var updated = shifts.ToList(); updated[^1] = closed;
        try
        {
            ShiftStorage.Write(updated); shifts = updated; ConfirmShiftClose = false;
            RefreshShift(); Notice = $"Зміну закрито · звіт №{closed.ReportNumber:0000}.";
        }
        catch (Exception) { Notice = "Не вдалося закрити зміну."; }
    }
    [RelayCommand] private void StartShift()
    {
        if (!IsAdmin || ShiftOpen) return;
        var updated = shifts.ToList(); updated.Add(new ShiftRecord(DateTime.Now));
        try { ShiftStorage.Write(updated); shifts = updated; RefreshShift(); Notice = "Нову зміну відкрито."; }
        catch (Exception) { Notice = "Не вдалося відкрити зміну."; }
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
        if (ReplaceOrder(SelectedCheck, updated)) Notice = "Позиції передано на виготовлення.";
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

