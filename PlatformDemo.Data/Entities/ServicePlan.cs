namespace PlatformDemo.Data.Entities;

public class ServicePlan
{
    public int Id { get; set; }

    public DateTime DateOfPurchase { get; set; }

    // Navigation property: one ServicePlan can have zero or more Timesheets
    public ICollection<Timesheet> Timesheets { get; set; } = new List<Timesheet>();
}
