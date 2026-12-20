namespace ConferenceRoom.Models;

public class Equipment
{
    public string Name { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public DateTime LastMaintenance { get; set; }
    public bool IsWorking { get; set; } = true;

    public bool NeedsMaintenance(int daysInterval)
    {
        return (DateTime.Now - LastMaintenance).Days >= daysInterval;
    }

    public string GetStatus()
    {
        return IsWorking ? "Работает" : "Неисправен";
    }
}
