# Landing Page Base — Blazor WebAssembly + MudBlazor

Base genérica e reutilizável de **landing page de alta conversão** para vender
sites, sistemas e apps. Cada seção é um componente isolado, o conteúdo vem de
uma camada de serviços (fácil de trocar por uma API real) e a marca inteira é
configurável em um único lugar.

Stack: **.NET 8 · Blazor WebAssembly (standalone) · MudBlazor 7**.

---

## Como rodar

Pré-requisitos: [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet restore
dotnet run
```

Abra o endereço mostrado no terminal (ex.: `https://localhost:7150`).

Para publicar como site estático (GitHub Pages, Netlify, Vercel, S3, etc.):

```bash
dotnet publish -c Release -o publish
# os arquivos ficam em publish/wwwroot
```

---

## Estrutura

```
LandingPageBase/
├── Program.cs                 # DI: MudBlazor, SiteSettings, serviços
├── App.razor                  # Router
├── LandingTheme.cs            # Paleta + tipografia (MudTheme)
├── Models/
│   ├── ContentModels.cs       # ServiceItem, CatalogItem, ProcessStep, ...
│   ├── ContactMessage.cs      # Model do formulário (com validação)
│   └── SiteSettings.cs        # Marca, e-mail, WhatsApp, redes
├── Services/
│   ├── IContentService.cs     # Fonte de conteúdo (interface)
│   ├── ContentService.cs      # Conteúdo mock — TROQUE pelos dados reais
│   ├── IContactService.cs     # Envio do formulário (interface)
│   ├── ContactService.cs      # Stub — TROQUE por POST à sua API
│   └── ModelValidator.cs      # Validação DataAnnotations p/ MudForm
├── Layout/
│   └── MainLayout.razor       # Providers MudBlazor + chrome compartilhado
├── Pages/
│   └── Home.razor             # Compõe as seções em cascata
├── Components/
│   ├── Sections/              # Uma seção = um componente
│   │   ├── HeroSection.razor
│   │   ├── StatsSection.razor
│   │   ├── ServicesSection.razor
│   │   ├── CatalogSection.razor
│   │   ├── ProcessSection.razor
│   │   ├── TestimonialsSection.razor
│   │   ├── CollaboratorsSection.razor
│   │   ├── CtaSection.razor
│   │   ├── ContactSection.razor
│   │   └── FooterSection.razor
│   └── Shared/
│       ├── NavMenu.razor          # Navbar responsiva
│       ├── SideContactBar.razor   # Ícones de contato na lateral
│       ├── ScrollToTop.razor      # Botão voltar ao topo
│       └── SectionHeader.razor    # Cabeçalho reutilizável
└── wwwroot/
    ├── index.html
    ├── css/app.css            # Todo o visual (usa variáveis do tema)
    └── js/animations.js       # Scroll-reveal + efeito da navbar
```

Fluxo em cascata da página (`Home.razor`):
**Hero → Stats → Serviços → Catálogo → Processo → Depoimentos → Equipe → CTA → Contato → Footer**

---

## Onde customizar

1. **Marca e contato** → `Program.cs`, bloco `new SiteSettings { ... }`
   (nome, e-mail, WhatsApp, redes sociais). Reflete em toda a página.
2. **Cores e fontes** → `LandingTheme.cs`. Troque os hex de `PaletteLight` /
   `PaletteDark` e as fontes. As fontes são carregadas em `wwwroot/index.html`.
3. **Conteúdo** (serviços, catálogo, equipe, depoimentos) → `Services/ContentService.cs`.
   As imagens de exemplo usam `picsum.photos`/`pravatar.cc` — troque por assets
   em `wwwroot/` ou URLs reais.
4. **Envio do formulário** → `Services/ContactService.cs`. Há um exemplo comentado
   de `HttpClient.PostAsJsonAsync` para ligar a uma API de verdade.
5. **Estilos finos / animações** → `wwwroot/css/app.css` e `wwwroot/js/animations.js`.

---

## Detalhes de implementação

- **Tema claro/escuro** automático conforme a preferência do sistema, com toggle na navbar.
- **Scroll-reveal** via `IntersectionObserver`; respeita `prefers-reduced-motion`.
- **Validação** do formulário por DataAnnotations no `ContactMessage`, integrada ao `MudForm`.
- Todo o CSS usa as variáveis `--mud-palette-*`, então mudar o tema reflete no CSS custom.

> A versão do MudBlazor está fixada em `7.15.0` no `.csproj`. Atualize à vontade
> com `dotnet add package MudBlazor`.
