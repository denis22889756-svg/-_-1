using System.Text.Json;

namespace RepairWorkshop;

public static class RequestStorage
{
    private static readonly string FilePath =
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "requests.json");

    public static List<RepairRequest> Load()
    {
        try
        {
            if (!File.Exists(FilePath)) return new List<RepairRequest>();
            return JsonSerializer.Deserialize<List<RepairRequest>>(File.ReadAllText(FilePath))
                   ?? new List<RepairRequest>();
        }
        catch
        {
            MessageBox.Show("Не удалось прочитать файл заявок. Будет открыт пустой список.",
                "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return new List<RepairRequest>();
        }
    }

    public static void Save(List<RepairRequest> requests)
    {
        var json = JsonSerializer.Serialize(requests, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(FilePath, json);
    }
}
