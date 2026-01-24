using System.Globalization;
using PizzaShopW03.Components;
using PizzaShopW03.Services;
using PizzaShopW03.State;

var builder = WebApplication.CreateBuilder(args);

// ✅ Brazil formatting everywhere (currency, numbers, etc.)
var culture = new CultureInfo("pt-BR");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<PizzaService>();
builder.Services.AddScoped<OrderState>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

// ✅ THIS is required to serve /wwwroot/images/... and CSS/JS
app.UseStaticFiles();

// Keep if your project uses static web assets
app.MapStaticAssets();

app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();