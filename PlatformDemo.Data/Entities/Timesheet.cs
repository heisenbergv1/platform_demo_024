namespace PlatformDemo.Data.Entities;

public class Timesheet
{
    public int Id { get; set; }

    // Foreign key
    public int ServicePlanId { get; set; }

    // Navigation property: each Timesheet belongs to a ServicePlan
    public ServicePlan ServicePlan { get; set; }

    public DateTime StartDateTime { get; set; }

    public DateTime EndDateTime { get; set; }

    public string Description { get; set; } = string.Empty;
}
