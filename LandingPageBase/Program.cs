using LandingPageBase;
using LandingPageBase.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
});

// ---- MudBlazor ----
builder.Services.AddMudServices(config =>
{
    config.SnackbarConfiguration.PositionClass = MudBlazor.Defaults.Classes.Position.BottomEnd;
    config.SnackbarConfiguration.PreventDuplicates = true;
    config.SnackbarConfiguration.VisibleStateDuration = 4000;
});

// ---- Configuração central de marca/contato ----
// Ajuste nome, e-mail, WhatsApp e redes sociais em um único lugar.
builder.Services.AddSingleton(new LandingPageBase.Models.SiteSettings
{
    BrandName = "Studio",
    BrandSuffix = "Web",
    Tagline = "Sites que convertem visitantes em clientes",
    Email = "contato@seudominio.com",
    WhatsApp = "5599999999999",
    Phone = "+55 (99) 99999-9999",
    LinkedInUrl = "https://linkedin.com/company/seu-perfil",
    InstagramUrl = "https://instagram.com/seu-perfil",
    GitHubUrl = "https://github.com/seu-perfil",
});

// ---- Camada de dados / infraestrutura ----
// Troque estas implementações mock por integrações reais (API, CMS, banco) quando for para produção.
builder.Services.AddSingleton<IContentService, ContentService>();
builder.Services.AddScoped<IContactService, ContactService>();

await builder.Build().RunAsync();
