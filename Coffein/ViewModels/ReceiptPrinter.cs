using System.Runtime.InteropServices;
using System.Text;

namespace Coffein.ViewModels;

// Друк через системне вікно вибору принтера Windows.
public static class ReceiptPrinter
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct PrintDialog
    {
        public int Size;
        public IntPtr Owner, DevMode, DevNames, Dc;
        public uint Flags;
        public ushort FromPage, ToPage, MinPage, MaxPage, Copies;
        public IntPtr Instance, CustomData, PrintHook, SetupHook;
        public IntPtr PrintTemplateName, SetupTemplateName, PrintTemplate, SetupTemplate;
    }
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct DocInfo
    {
        public int Size;
        public string? Name, Output, DataType;
        public int Type;
    }
    [StructLayout(LayoutKind.Sequential)]
    private struct Rect { public int Left, Top, Right, Bottom; }

    [DllImport("comdlg32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool PrintDlgW(ref PrintDialog dialog);
    [DllImport("comdlg32.dll")]
    private static extern uint CommDlgExtendedError();
    [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
    private static extern int StartDocW(IntPtr dc, ref DocInfo info);
    [DllImport("gdi32.dll")] private static extern int StartPage(IntPtr dc);
    [DllImport("gdi32.dll")] private static extern int EndPage(IntPtr dc);
    [DllImport("gdi32.dll")] private static extern int EndDoc(IntPtr dc);
    [DllImport("gdi32.dll")] private static extern int AbortDoc(IntPtr dc);
    [DllImport("gdi32.dll")] private static extern bool DeleteDC(IntPtr dc);
    [DllImport("gdi32.dll")] private static extern int GetDeviceCaps(IntPtr dc, int index);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int DrawTextW(IntPtr dc, string text, int length, ref Rect rect, uint format);
    [DllImport("kernel32.dll")] private static extern IntPtr GlobalFree(IntPtr memory);
    [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr CreateFontW(int height, int width, int escapement, int orientation,
        int weight, uint italic, uint underline, uint strikeOut, uint charSet, uint outputPrecision,
        uint clipPrecision, uint quality, uint pitchAndFamily, string face);
    [DllImport("gdi32.dll")] private static extern IntPtr SelectObject(IntPtr dc, IntPtr obj);
    [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr obj);

    public static bool Print(SavedOrder order)
    {
        if (!OperatingSystem.IsWindows()) throw new PlatformNotSupportedException();
        var dialog = new PrintDialog
        {
            Size = Marshal.SizeOf<PrintDialog>(),
            Flags = 0x100 | 0x8 | 0x4, // повернути контекст принтера
            Copies = 1
        };
        var started = false;
        var font = IntPtr.Zero;
        var previousFont = IntPtr.Zero;
        try
        {
            if (!PrintDlgW(ref dialog))
            {
                if (CommDlgExtendedError() != 0) throw new IOException("Print dialog failed.");
                return false;
            }
            var dc = dialog.Dc;
            if (dc == IntPtr.Zero) throw new IOException("Printer context unavailable.");
            var info = new DocInfo { Size = Marshal.SizeOf<DocInfo>(), Name = "Coffein · Чек" };
            if (StartDocW(dc, ref info) <= 0) throw new IOException("StartDoc failed.");
            started = true;
            if (StartPage(dc) <= 0) throw new IOException("StartPage failed.");
            var dpiX = GetDeviceCaps(dc, 88);
            var dpiY = GetDeviceCaps(dc, 90);
            var width = GetDeviceCaps(dc, 8);
            var height = GetDeviceCaps(dc, 10);
            font = CreateFontW(-Math.Max(12, dpiY * 11 / 72), 0, 0, 0, 400, 0, 0, 0, 1, 0, 0, 0, 0, "Segoe UI");
            if (font != IntPtr.Zero) previousFont = SelectObject(dc, font);
            var marginX = Math.Max(10, dpiX / 8);
            var y = Math.Max(10, dpiY / 8);
            var text = new StringBuilder()
                .AppendLine("Coffein").AppendLine("Чек")
                .AppendLine(order.TableText).AppendLine(DateTime.Now.ToString("dd.MM.yyyy HH:mm"))
                .AppendLine("------------------------")
                .AppendLine(order.ReceiptLines == null ? order.Items : string.Join(Environment.NewLine, order.ReceiptLines))
                .AppendLine("------------------------").AppendLine($"Оплата: {order.Payment}")
                .AppendLine($"Разом: {order.TotalText}")
                .AppendLine("Дякуємо за відвідування!").ToString();
            const uint wordBreak = 0x10, noPrefix = 0x800, calculate = 0x400;
            var rect = new Rect { Left = marginX, Top = y, Right = width - marginX, Bottom = height };
            var measured = rect;
            DrawTextW(dc, text, -1, ref measured, wordBreak | noPrefix | calculate);
            if (measured.Bottom > height) throw new IOException("Receipt exceeds printable page.");
            DrawTextW(dc, text, -1, ref rect, wordBreak | noPrefix);
            if (EndPage(dc) <= 0 || EndDoc(dc) <= 0) throw new IOException("Print failed.");
            started = false;
            return true;
        }
        finally
        {
            if (started && dialog.Dc != IntPtr.Zero) AbortDoc(dialog.Dc);
            if (previousFont != IntPtr.Zero && dialog.Dc != IntPtr.Zero) SelectObject(dialog.Dc, previousFont);
            if (font != IntPtr.Zero) DeleteObject(font);
            if (dialog.Dc != IntPtr.Zero) DeleteDC(dialog.Dc);
            if (dialog.DevMode != IntPtr.Zero) GlobalFree(dialog.DevMode);
            if (dialog.DevNames != IntPtr.Zero) GlobalFree(dialog.DevNames);
        }
    }
}

