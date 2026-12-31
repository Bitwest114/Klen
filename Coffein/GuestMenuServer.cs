using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using Avalonia.Platform;
using Avalonia.Threading;
using Coffein.ViewModels;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using QRCoder;

namespace Coffein;

public sealed class GuestMenuServer : IAsyncDisposable
{
    private const int Port = 5071;
    private readonly MainViewModel viewModel;
    private readonly Dictionary<int, string> tokens = Enumerable.Range(1, 6)
        .ToDictionary(table => table, _ => RandomNumberGenerator.GetHexString(16));
    private WebApplication? application;

    public GuestMenuServer(MainViewModel viewModel) => this.viewModel = viewModel;
    public bool HasNetworkAddress { get; private set; }

    public IReadOnlyList<GuestTableLink> CreateLinks()
    {
        var address = FindLocalAddress();
        HasNetworkAddress = address != null;
        if (address == null) return Array.Empty<GuestTableLink>();
        var links = new List<GuestTableLink>();
        using var generator = new QRCodeGenerator();
        foreach (var pair in tokens.OrderBy(x => x.Key))
        {
            var url = $"{address}/?table={pair.Key}&token={pair.Value}";
            using var data = generator.CreateQrCode(url, QRCodeGenerator.ECCLevel.M);
            var bytes = new PngByteQRCode(data).GetGraphic(5);
            using var stream = new MemoryStream(bytes);
            links.Add(new GuestTableLink(pair.Key, url, new Avalonia.Media.Imaging.Bitmap(stream)));
        }
        return links;
    }

    public async Task StartAsync()
    {
        var webRoot = Path.Combine(AppContext.BaseDirectory, "GuestWeb");
        if (!File.Exists(Path.Combine(webRoot, "index.html")))
            throw new DirectoryNotFoundException("Гостьове меню не знайдено.");

        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { WebRootPath = webRoot });
        builder.WebHost.UseUrls($"http://0.0.0.0:{Port}");
        builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = 64 * 1024);

        var app = builder.Build();
        app.UseDefaultFiles();
        app.UseStaticFiles();

        app.MapGet("/api/menu", (HttpRequest request) =>
        {
            if (!TryGetTable(request.Query["token"], out var table)) return Results.Unauthorized();
            var products = MenuData.Items.Select(product => new
            {
                product.ImageName,
                product.Name,
                product.Category,
                product.Price,
                image = $"/api/images/{Uri.EscapeDataString(product.ImageName)}"
            });
            return Results.Ok(new { table, products });
        });

        app.MapGet("/api/images/{imageName}", (string imageName) =>
        {
            if (!MenuData.Items.Any(product => product.ImageName == imageName))
                return Results.NotFound();
            try
            {
                var stream = AssetLoader.Open(new Uri(
                    $"avares://Coffein/Assets/Products/{imageName}.jpg"));
                return Results.File(stream, "image/jpeg");
            }
            catch (Exception) { return Results.NotFound(); }
        });

        app.MapPost("/api/orders", async (GuestOrderSubmission request) =>
        {
            if (request.Items == null || request.Items.Count == 0 || request.Items.Count > 30)
                return Results.BadRequest(new { message = "Додай позиції в замовлення." });
            if (!TryGetTable(request.Token, out var table))
                return Results.Unauthorized();

            string message = "";
            var orderTable = request.Pickup ? 0 : table;
            var saved = await Dispatcher.UIThread.InvokeAsync(
                () => viewModel.TryAddGuestOrder(orderTable, request.Items, out message));
            return saved
                ? Results.Ok(new { message = request.Pickup
                    ? "Замовлення на самовиніс передано. Заберіть його біля стійки."
                    : $"Замовлення для столика {table:00} передано." })
                : Results.BadRequest(new { message });
        });

        await app.StartAsync();
        application = app;
    }

    private bool TryGetTable(string? token, out int table)
    {
        table = 0;
        if (string.IsNullOrWhiteSpace(token)) return false;
        foreach (var entry in tokens)
        {
            var expected = Encoding.UTF8.GetBytes(entry.Value);
            var supplied = Encoding.UTF8.GetBytes(token);
            if (expected.Length == supplied.Length
                && CryptographicOperations.FixedTimeEquals(expected, supplied))
            {
                table = entry.Key;
                return true;
            }
        }
        return false;
    }

    private static string? FindLocalAddress()
    {
        try
        {
            var addresses = NetworkInterface.GetAllNetworkInterfaces()
                .Where(network => network.OperationalStatus == OperationalStatus.Up
                    && network.NetworkInterfaceType is NetworkInterfaceType.Wireless80211
                        or NetworkInterfaceType.Ethernet)
                .SelectMany(network => network.GetIPProperties().UnicastAddresses)
                .Select(address => address.Address)
                .Where(address => address.AddressFamily == AddressFamily.InterNetwork
                    && !IPAddress.IsLoopback(address)
                    && !address.ToString().StartsWith("169.254.", StringComparison.Ordinal))
                .ToList();
            var preferred = addresses.FirstOrDefault(address =>
                address.ToString().StartsWith("192.168.", StringComparison.Ordinal)
                || address.ToString().StartsWith("10.", StringComparison.Ordinal)
                || (address.ToString().StartsWith("172.", StringComparison.Ordinal)
                    && int.TryParse(address.ToString().Split('.')[1], out var second)
                    && second is >= 16 and <= 31));
            var selected = preferred ?? addresses.FirstOrDefault();
            return selected == null ? null : $"http://{selected}:{Port}";
        }
        catch (Exception) { return null; }
    }

    public async ValueTask DisposeAsync()
    {
        if (application != null)
        {
            await application.StopAsync();
            await application.DisposeAsync();
        }
    }
}

