using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
// Resolve the SQLite file against the project folder (not the current working directory),
// so every launch — Rider, dotnet run, or the built exe — uses the same sis.db.
var sisConnection = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder(
    builder.Configuration.GetConnectionString("Sis"));
sisConnection.DataSource = Path.Combine(builder.Environment.ContentRootPath, sisConnection.DataSource);

builder.Services.AddDbContext<SisDbContext>(options =>
    options.UseSqlite(sisConnection.ToString()));

var app = builder.Build();

// Create the database / apply any pending migrations on startup.
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<SisDbContext>().Database.Migrate();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
