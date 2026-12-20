using ConferenceRoom.Models;
using ConferenceRoom.Services;
using Xunit;

namespace ConferenceRoom.Tests;

public class MaintenanceServiceTests
{
    [Fact]
    public void AddEquipment_IncreasesCount()
    {
        var service = new MaintenanceService();
        service.AddEquipment(new Equipment { Name = "Проектор" });
        Assert.Equal(1, service.GetTotalEquipmentCount());
    }

    [Fact]
    public void GetFaultyEquipment_ReturnsOnlyFaulty()
    {
        var service = new MaintenanceService();
        service.AddEquipment(new Equipment { Name = "Проектор", IsWorking = true });
        service.AddEquipment(new Equipment { Name = "Экран", IsWorking = false });

        var faulty = service.GetFaultyEquipment();
        Assert.Single(faulty);
        Assert.Equal("Экран", faulty[0].Name);
    }

    [Fact]
    public void MarkAsMaintained_UpdatesLastMaintenance()
    {
        var service = new MaintenanceService();
        var eq = new Equipment { Name = "Проектор", LastMaintenance = DateTime.Now.AddDays(-100) };
        service.AddEquipment(eq);

        service.MarkAsMaintained("Проектор");

        var due = service.GetEquipmentDueForMaintenance(30);
        Assert.Empty(due);
    }

    [Fact]
    public void GetEquipmentDueForMaintenance_ReturnsOverdue()
    {
        var service = new MaintenanceService();
        service.AddEquipment(new Equipment { Name = "Проектор", LastMaintenance = DateTime.Now.AddDays(-40) });
        service.AddEquipment(new Equipment { Name = "Монитор", LastMaintenance = DateTime.Now.AddDays(-5) });

        var due = service.GetEquipmentDueForMaintenance(30);
        Assert.Single(due);
        Assert.Equal("Проектор", due[0].Name);
    }

    [Fact]
    public void MaintenanceSchedule_Daily_Returns1Day()
    {
        var schedule = new MaintenanceSchedule { Frequency = "daily" };
        Assert.Equal(1, schedule.GetIntervalDays());
    }

    [Fact]
    public void MaintenanceSchedule_Weekly_Returns7Days()
    {
        var schedule = new MaintenanceSchedule { Frequency = "weekly" };
        Assert.Equal(7, schedule.GetIntervalDays());
    }

    [Fact]
    public void MaintenanceSchedule_Monthly_Returns30Days()
    {
        var schedule = new MaintenanceSchedule { Frequency = "monthly" };
        Assert.Equal(30, schedule.GetIntervalDays());
    }

    [Fact]
    public void MaintenanceSchedule_Quarterly_Returns90Days()
    {
        var schedule = new MaintenanceSchedule { Frequency = "quarterly" };
        Assert.Equal(90, schedule.GetIntervalDays());
    }

    [Fact]
    public void MaintenanceSchedule_Yearly_Returns365Days()
    {
        var schedule = new MaintenanceSchedule { Frequency = "yearly" };
        Assert.Equal(365, schedule.GetIntervalDays());
    }
}
