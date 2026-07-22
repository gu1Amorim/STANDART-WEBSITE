using LandingPageBase.Models;
using MudBlazor;

namespace LandingPageBase.Services;

/// <summary>
/// Conteúdo de exemplo (placeholder). Substitua os textos, imagens e dados
/// pelos do seu cliente. As imagens usam o serviço picsum.photos apenas
/// como placeholder — troque por assets em wwwroot/ ou URLs reais.
/// </summary>
public sealed class ContentService : IContentService
{
    public IReadOnlyList<StatItem> GetStats() => new[]
    {
        new StatItem("+120", "Projetos entregues"),
        new StatItem("98%", "Clientes satisfeitos"),
        new StatItem("7 dias", "Entrega média do MVP"),
        new StatItem("24/7", "Suporte dedicado"),
    };

    public IReadOnlyList<ServiceItem> GetServices() => new[]
    {
        new ServiceItem(
            Icons.Material.Filled.Web,
            "Landing Pages",
            "Páginas de alta conversão pensadas para transformar visitantes em leads e vendas.",
            new[] { "Design responsivo", "SEO técnico", "Otimização de conversão" }),
        new ServiceItem(
            Icons.Material.Filled.ShoppingCart,
            "Lojas & E-commerce",
            "Plataformas de venda completas, integradas a pagamento e logística.",
            new[] { "Checkout otimizado", "Gestão de estoque", "Integração de pagamentos" }),
        new ServiceItem(
            Icons.Material.Filled.PhoneIphone,
            "Aplicativos",
            "Apps web e mobile performáticos com a mesma base de código.",
            new[] { "Web + Mobile", "Offline-first", "Publicação nas lojas" }),
        new ServiceItem(
            Icons.Material.Filled.Dashboard,
            "Sistemas & Dashboards",
            "Painéis administrativos e sistemas sob medida para o seu negócio.",
            new[] { "APIs REST", "Relatórios em tempo real", "Controle de acesso" }),
        new ServiceItem(
            Icons.Material.Filled.Palette,
            "Identidade Visual",
            "Marca, cores e tipografia coerentes em todos os pontos de contato.",
            new[] { "Logo & paleta", "Design system", "Guia de marca" }),
        new ServiceItem(
            Icons.Material.Filled.Speed,
            "Performance & SEO",
            "Sites rápidos, indexáveis e prontos para escalar tráfego.",
            new[] { "Core Web Vitals", "Auditoria técnica", "Analytics" }),
    };

    public IReadOnlyList<CatalogItem> GetCatalog() => new[]
    {
        new CatalogItem("Nimbus SaaS", "Web App", "Plataforma de gestão financeira com dashboard em tempo real.",
            "https://picsum.photos/seed/nimbus/800/600", "#", new[] { "Blazor", "PostgreSQL", "SaaS" }),
        new CatalogItem("Verde Market", "E-commerce", "Loja de produtos orgânicos com checkout otimizado.",
            "https://picsum.photos/seed/verde/800/600", "#", new[] { "E-commerce", "Pagamentos" }),
        new CatalogItem("Aurora Clinic", "Landing Page", "Página de captação para clínica estética.",
            "https://picsum.photos/seed/aurora/800/600", "#", new[] { "Landing", "Conversão" }),
        new CatalogItem("Fleet Control", "Sistema", "Gestão de frota para transportadoras.",
            "https://picsum.photos/seed/fleet/800/600", "#", new[] { ".NET MAUI", "Logística" }),
        new CatalogItem("Studio Portfolio", "Web App", "Portfólio interativo para agência criativa.",
            "https://picsum.photos/seed/studio/800/600", "#", new[] { "Portfólio", "Animações" }),
        new CatalogItem("Rota Segura", "Aplicativo", "App de rastreamento de entregas em tempo real.",
            "https://picsum.photos/seed/rota/800/600", "#", new[] { "Mobile", "Realtime" }),
    };

    public IReadOnlyList<ProcessStep> GetProcess() => new[]
    {
        new ProcessStep(1, Icons.Material.Filled.Chat, "Descoberta",
            "Entendemos seu negócio, público e objetivos antes de qualquer linha de código."),
        new ProcessStep(2, Icons.Material.Filled.DesignServices, "Design",
            "Prototipamos a interface e a jornada de conversão para sua aprovação."),
        new ProcessStep(3, Icons.Material.Filled.Code, "Desenvolvimento",
            "Codificamos com boas práticas, testes e revisões contínuas."),
        new ProcessStep(4, Icons.Material.Filled.RocketLaunch, "Lançamento",
            "Publicamos, monitoramos as métricas e ajustamos para maximizar resultados."),
    };

    public IReadOnlyList<Testimonial> GetTestimonials() => new[]
    {
        new Testimonial(
            "Dobramos os leads no primeiro mês após o novo site. Profissionalismo do início ao fim.",
            "Marina Costa", "CEO, Aurora Clinic", "https://i.pravatar.cc/150?img=47", 5),
        new Testimonial(
            "Entrega rápida, comunicação clara e um resultado que superou o briefing.",
            "Rafael Duarte", "Fundador, Verde Market", "https://i.pravatar.cc/150?img=12", 5),
        new Testimonial(
            "O sistema organizou toda a nossa operação. Recomendo sem pensar duas vezes.",
            "Juliana Prado", "Diretora, Fleet Control", "https://i.pravatar.cc/150?img=32", 5),
    };

    public IReadOnlyList<Collaborator> GetCollaborators() => new[]
    {
        new Collaborator("Nome Sobrenome", "Lead Técnico & Full-Stack",
            "Responsável pela arquitetura e pelo relacionamento com o cliente.",
            "https://i.pravatar.cc/300?img=68",
            "https://linkedin.com", "https://github.com", "pessoa1@seudominio.com"),
        new Collaborator("Nome Sobrenome", "Arquiteto de Software",
            "Define padrões, infraestrutura e escalabilidade dos projetos.",
            "https://i.pravatar.cc/300?img=51",
            "https://linkedin.com", "https://github.com", "pessoa2@seudominio.com"),
        new Collaborator("Nome Sobrenome", "Designer de Produto",
            "Cuida da experiência, da interface e da identidade visual.",
            "https://i.pravatar.cc/300?img=45",
            "https://linkedin.com", null, "pessoa3@seudominio.com"),
        new Collaborator("Nome Sobrenome", "Especialista em Growth",
            "Otimiza conversão, SEO e campanhas de aquisição.",
            "https://i.pravatar.cc/300?img=15",
            "https://linkedin.com", null, "pessoa4@seudominio.com"),
    };

    public IReadOnlyList<string> GetProjectTypes() => new[]
    {
        "Landing Page", "Site institucional", "E-commerce",
        "Aplicativo", "Sistema/Dashboard", "Identidade visual", "Outro",
    };
}
