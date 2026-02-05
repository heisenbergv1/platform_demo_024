using Microsoft.EntityFrameworkCore;
using PlatformDemo.Data; // namespace of your class library

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register ApplicationDbContext with SQL Server using LocalDB
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    DbSeeder.Seed(db);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage(); // developer-friendly exception page
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts(); // production HSTS
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Map default controller route (MVC)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=ServicePlans}/{action=Index}/{id?}");

app.Run();
