using BerthPlannerRemote.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient<BerthApiClient>(client =>
{
    var address = builder.Configuration["Api:BaseUrl"]
        ?? throw new InvalidOperationException("Set Api:BaseUrl in appsettings.json.");
    client.BaseAddress = new Uri(address.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(15);
});

var app = builder.Build();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Vessels}/{action=Index}/{id?}");
app.Run();
