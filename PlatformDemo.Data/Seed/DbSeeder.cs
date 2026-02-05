using Microsoft.EntityFrameworkCore;
using PlatformDemo.Data.Entities;

namespace PlatformDemo.Data;

public static class DbSeeder
{
    public static void Seed(ApplicationDbContext context)
    {
        // Ensure database is created
        context.Database.Migrate();

        // If data already exists, skip seeding
        if (context.ServicePlans.Any()) return;

        var random = new Random();

        // Seed 10–15 ServicePlans
        int servicePlanCount = random.Next(10, 16);

        for (int i = 0; i < servicePlanCount; i++)
        {
            var purchaseDate = DateTime.Today.AddDays(-random.Next(1, 365));

            var servicePlan = new ServicePlan
            {
                DateOfPurchase = purchaseDate
            };

            // Seed 0–5 Timesheets for each ServicePlan
            int timesheetCount = random.Next(0, 6);
            for (int j = 0; j < timesheetCount; j++)
            {
                var start = purchaseDate.AddDays(random.Next(0, 30))
                                        .AddHours(random.Next(0, 8))
                                        .AddMinutes(random.Next(0, 60));
                var end = start.AddHours(random.Next(1, 8));

                servicePlan.Timesheets.Add(new Timesheet
                {
                    StartDateTime = start,
                    EndDateTime = end,
                    Description = $"Worked on task #{j + 1}"
                });
            }

            context.ServicePlans.Add(servicePlan);
        }

        context.SaveChanges();
    }
}