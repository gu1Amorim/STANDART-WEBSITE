namespace LandingPageBase.Models;

/// <summary>
/// Configuração central de marca e contato.
/// Ponto único para renomear o site, trocar links sociais, e-mail e WhatsApp.
/// </summary>
public class SiteSettings
{
    public string BrandName { get; set; } = "Studio";
    public string BrandSuffix { get; set; } = "Web";
    public string Tagline { get; set; } = "Sites que convertem visitantes em clientes";

    public string Email { get; set; } = "contato@seudominio.com";
    public string WhatsApp { get; set; } = "5599999999999";     // formato internacional, só dígitos
    public string Phone { get; set; } = "+55 (99) 99999-9999";

    public string LinkedInUrl { get; set; } = "https://linkedin.com/company/seu-perfil";
    public string InstagramUrl { get; set; } = "https://instagram.com/seu-perfil";
    public string GitHubUrl { get; set; } = "https://github.com/seu-perfil";

    public string WhatsAppLink => $"https://wa.me/{WhatsApp}";
    public string MailLink => $"mailto:{Email}";
    public string FullBrand => $"{BrandName}{BrandSuffix}";
}
