using Microsoft.EntityFrameworkCore;
using MotocrossHistory.Components;
using MotocrossHistory.Data;



var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register DbContext (MySQL)
var conn = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<MotoContext>(options =>
    options.UseMySql(conn, ServerVersion.AutoDetect(conn))
);

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// Map Blazor server hub
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MotoContext>();
    SeedData.Initialize(db);
}

app.Run();

