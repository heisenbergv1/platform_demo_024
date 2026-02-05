namespace PlatformDemo.Web.Models;

public class ServicePlanListViewModel
{
    public int ServicePlanId { get; set; }
    public DateTime DateOfPurchase { get; set; }
    public int TimesheetCount { get; set; }

    public string TimesheetIndicator => TimesheetCount switch
    {
        0 => "⚪",
        1 or 2 => "🟢",
        3 or 4 => "🟡",
        _ => "🔴"
    };
}
