var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// ✅ Add Session (for history)
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// app.UseHttpsRedirection(); // optional if you want only http
app.UseStaticFiles();

app.UseRouting();

// ✅ Use Session (must be before MapRazorPages)
app.UseSession();

app.MapRazorPages();

app.Run();
