using BlazorOrderApp.Application.Interfaces;
using BlazorOrderApp.Application.Services;
using BlazorOrderApp.Infrastructure.Data;
using BlazorOrderApp.Infrastructure.Repositories;
using BlazorOrderApp.Web;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// ----- Blazor -----
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ----- MudBlazor -----
builder.Services.AddMudServices(config =>
{
    config.SnackbarConfiguration.PositionClass = MudBlazor.Defaults.Classes.Position.BottomRight;
    config.SnackbarConfiguration.PreventDuplicates = false;
    config.SnackbarConfiguration.NewestOnTop = true;
    config.SnackbarConfiguration.ShowCloseIcon = true;
    config.SnackbarConfiguration.VisibleStateDuration = 3000;
});

// ----- EF Core – SQL Server -----
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOpts => sqlOpts.EnableRetryOnFailure()));

// ----- Repositories -----
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// ----- Application Services -----
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

// ----- Database initialisation (create schema + seed) -----
var initLogger = app.Services.GetRequiredService<ILogger<Program>>();
await DbInitializer.InitialiseAsync(app.Services, initLogger);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
