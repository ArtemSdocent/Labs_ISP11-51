using System.Linq;
using ConferenceRoom.Models;

namespace ConferenceRoom.Services;

public class MaintenanceService
{
    private readonly List<Equipment> _equipment = new();

    public void AddEquipment(Equipment equipment)
    {
        _equipment.Add(equipment);
    }

    public List<Equipment> GetEquipmentDueForMaintenance(int daysInterval)
    {
        return _equipment.Where(e => e.NeedsMaintenance(daysInterval)).ToList();
    }

    public List<Equipment> GetFaultyEquipment()
    {
        return _equipment.Where(e => !e.IsWorking).ToList();
    }

    public void MarkAsMaintained(string equipmentName)
    {
        var eq = _equipment.FirstOrDefault(e => e.Name == equipmentName);
        if (eq != null)
        {
            eq.LastMaintenance = DateTime.Now;
            eq.IsWorking = true;
        }
    }

    public int GetTotalEquipmentCount()
    {
        return _equipment.Count;
    }
}
