namespace ConferenceRoom.Models;

public class MaintenanceSchedule
{
    public string TaskName { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public int GetIntervalDays()
    {
        return Frequency.ToLower() switch
        {
            "daily" => 1,
            "weekly" => 7,
            "monthly" => 30,
            "quarterly" => 90,
            "yearly" => 365,
            _ => throw new ArgumentException($"Неизвестная частота: {Frequency}")
        };
    }
}
