using Microsoft.EntityFrameworkCore;
using CarCareApp.Data;
using CarCareApp.Services;
using CarCareApp.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=CarCare.db"));

builder.Services.AddRazorPages();

// Register services
builder.Services.AddScoped<OilService>();
builder.Services.AddScoped<BrakeService>();
builder.Services.AddScoped<TireService>();
builder.Services.AddScoped<GearboxService>();
builder.Services.AddScoped<BatteryService>();
builder.Services.AddScoped<CoolantService>();

builder.Services.AddProgressiveWebApp();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.UseMiddleware<LayoutDataMiddleware>();
app.MapRazorPages();

// Ensure database exists
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();
}

app.Run();