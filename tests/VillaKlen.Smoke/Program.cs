using VillaKlen.ViewModels;

string? saved = null;
OrderStorage.Read = () => saved;
OrderStorage.Write = json => saved = json;
static void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
}

var vm = new MainViewModel();
Check(vm.IsLogin, "Login screen");
vm.Password = "wrong";
vm.LoginCommand.Execute(null);
Check(vm.IsLogin && vm.HasNotice, "Invalid code rejected");
vm.Password = "5555520";
vm.LoginCommand.Execute(null);
Check(vm.IsMenu, "Login");
vm.SearchText = "американо";
Check(vm.Products.Count == 2, "Search");
vm.ClearSearchCommand.Execute(null);
vm.AddCommand.Execute(vm.Products[0]);
vm.SaveOrderCommand.Execute(null);
Check(vm.OpenChecks.Single().Total == 50, "Open check");
vm.AddCommand.Execute(vm.Products[1]);
vm.SaveOrderCommand.Execute(null);
Check(vm.OpenChecks.Single().Total == 110, "Add to table check");
vm.OpenCheckCommand.Execute(vm.OpenChecks.Single());
Check(vm.IsCheckout && !vm.CanClose, "Payment required to close");
vm.SelectPaymentCommand.Execute("Картка");
vm.CloseCheckCommand.Execute(null);
Check(!vm.HasOpenChecks && vm.TodayTotal == "110 ₴", "Close and statistics");
Check(vm.TodayOrders.Single().Payment == "Картка", "Payment saved");
Check(new MainViewModel().TodayOrders.Single().Total == 110, "Persistence");
Console.WriteLine("Villa Klen smoke tests passed.");
