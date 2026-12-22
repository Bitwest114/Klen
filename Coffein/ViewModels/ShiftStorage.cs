using System.Text.Json;

namespace Coffein.ViewModels;

public static class ShiftStorage
{
    private static string Folder => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Coffein");
    private static string FilePath => Path.Combine(Folder, "shifts.json");

    public static List<ShiftRecord> Read() => File.Exists(FilePath)
        ? JsonSerializer.Deserialize(File.ReadAllText(FilePath), OrderJsonContext.Default.ListShiftRecord) ?? new()
        : new();

    public static void Write(List<ShiftRecord> shifts)
    {
        Directory.CreateDirectory(Folder);
        var temporaryFile = FilePath + ".tmp";
        File.WriteAllText(temporaryFile, JsonSerializer.Serialize(shifts, OrderJsonContext.Default.ListShiftRecord));
        File.Move(temporaryFile, FilePath, overwrite: true);
    }
}
