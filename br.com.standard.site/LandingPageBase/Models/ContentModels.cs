namespace LandingPageBase.Models;

/// <summary>Item de serviço/modelo oferecido (seção "Serviços").</summary>
public record ServiceItem(
    string Icon,          // nome do ícone MudBlazor (ex.: Icons.Material.Filled.Web)
    string Title,
    string Description,
    IReadOnlyList<string> Features);

/// <summary>Projeto/produto exibido no catálogo/portfólio.</summary>
public record CatalogItem(
    string Title,
    string Category,
    string Description,
    string ImageUrl,       // pode ser URL externa ou caminho em wwwroot
    string? LinkUrl,
    IReadOnlyList<string> Tags);

/// <summary>Etapa do processo de trabalho (sequência real, ordem importa).</summary>
public record ProcessStep(
    int Number,
    string Icon,
    string Title,
    string Description);

/// <summary>Depoimento de cliente.</summary>
public record Testimonial(
    string Quote,
    string Author,
    string Role,
    string AvatarUrl,
    int Rating);           // 1..5

/// <summary>Membro da equipe (seção "Colaboradores").</summary>
public record Collaborator(
    string Name,
    string Role,
    string Bio,
    string AvatarUrl,
    string? LinkedInUrl,
    string? GitHubUrl,
    string? Email);

/// <summary>Métrica de destaque (barra de estatísticas/prova social).</summary>
public record StatItem(
    string Value,
    string Label);
