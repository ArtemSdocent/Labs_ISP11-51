using ConferenceRoom.Models;
using Xunit;

namespace ConferenceRoom.Tests;

public class EquipmentTests
{
    [Fact]
    public void NewEquipment_IsWorking_ByDefault()
    {
        var eq = new Equipment { Name = "Проектор", Model = "Epson EB-X51" };
        Assert.True(eq.IsWorking);
    }

    [Fact]
    public void GetStatus_WorkingEquipment_ReturnsРаботает()
    {
        var eq = new Equipment { IsWorking = true };
        Assert.Equal("Работает", eq.GetStatus());
    }

    [Fact]
    public void GetStatus_FaultyEquipment_ReturnsНеисправен()
    {
        var eq = new Equipment { IsWorking = false };
        Assert.Equal("Неисправен", eq.GetStatus());
    }

    [Fact]
    public void NeedsMaintenance_Overdue_ReturnsTrue()
    {
        var eq = new Equipment { LastMaintenance = DateTime.Now.AddDays(-40) };
        Assert.True(eq.NeedsMaintenance(30));
    }

    [Fact]
    public void NeedsMaintenance_NotOverdue_ReturnsFalse()
    {
        var eq = new Equipment { LastMaintenance = DateTime.Now.AddDays(-5) };
        Assert.False(eq.NeedsMaintenance(30));
    }
}
