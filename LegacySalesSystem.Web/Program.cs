using LegacySalesSystem.Web.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var app = builder.Build();

DbManager.InitializeDatabase();
if (!System.IO.File.Exists(DbManager.DbPath) || new System.IO.FileInfo(DbManager.DbPath).Length == 0)
{
    DataSeeder.SeedData();
}

app.UseStaticFiles();
app.MapRazorPages();
app.Run();
