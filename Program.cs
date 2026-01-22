using System.Globalization;
using Microsoft.AspNetCore.Localization;
using PizzaShopW03.Components;
using PizzaShopW03.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// App services
builder.Services.AddSingleton<PizzaService>();

var app = builder.Build();

// Force Brazil culture (pt-BR) so ToString("C") prints R$
var brCulture = new CultureInfo("pt-BR");
var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(brCulture),
    SupportedCultures = [brCulture],
    SupportedUICultures = [brCulture]
};
app.UseRequestLocalization(localizationOptions);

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