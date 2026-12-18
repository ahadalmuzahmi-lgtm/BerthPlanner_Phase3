using Microsoft.EntityFrameworkCore;
using BerthPlannerMVC.Data;
using BerthPlannerMVC.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<BerthPlannerContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("BerthPlannerConnection")));

builder.Services.AddScoped<BerthPlannerService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();