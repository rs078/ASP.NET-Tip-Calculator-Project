var builder = WebApplication.CreateBuilder(args);

// MVC: registers controllers + Razor views
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();

// MVC: maps requests to controllers using the default route pattern:
// {controller=Home}/{action=Index}/{id?}
// So "/" → HomeController.Index()
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
