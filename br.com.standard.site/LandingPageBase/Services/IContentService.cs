using LandingPageBase.Models;

namespace LandingPageBase.Services;

/// <summary>
/// Fonte de conteúdo do site. Hoje devolve dados mock em memória.
/// Para produção: implemente uma versão que consome sua API/CMS
/// (ex.: HttpContentService) e troque o registro em Program.cs.
/// </summary>
public interface IContentService
{
    IReadOnlyList<StatItem> GetStats();
    IReadOnlyList<ServiceItem> GetServices();
    IReadOnlyList<CatalogItem> GetCatalog();
    IReadOnlyList<ProcessStep> GetProcess();
    IReadOnlyList<Testimonial> GetTestimonials();
    IReadOnlyList<Collaborator> GetCollaborators();
    IReadOnlyList<string> GetProjectTypes();
}
