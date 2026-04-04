using Microsoft.EntityFrameworkCore;
using New_folder__2_.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// Register EF Core with SQLite.
// The database file (tips.db) will be created automatically in the project root
// the first time the app runs — no manual setup needed.
builder.Services.AddDbContext<TipDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Data Source=tips.db"));

var app = builder.Build();

// EnsureCreated creates the database and tables if they don't exist yet.
// This replaces running "dotnet ef migrations" for a simple demo project.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TipDbContext>();
    db.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();

app.Run();
