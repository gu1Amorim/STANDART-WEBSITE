<div align="center">

# 🚀 Landing Page Base

**Template de landing page de alta conversão, pronto para vender sites, sistemas e apps.**

Cada seção é um componente isolado, o conteúdo vem de uma camada de serviços e a marca inteira é configurável em um único lugar.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Blazor](https://img.shields.io/badge/Blazor-WebAssembly-512BD4?style=for-the-badge&logo=blazor&logoColor=white)
![MudBlazor](https://img.shields.io/badge/MudBlazor-7.15-594AE2?style=for-the-badge)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![Status](https://img.shields.io/badge/status-template-06B6D4?style=for-the-badge)

[Demonstração](#-demonstração) •
[Funcionalidades](#-funcionalidades) •
[Como rodar](#%EF%B8%8F-como-rodar) •
[Customização](#-customização) •
[Arquitetura](#%EF%B8%8F-arquitetura)

</div>

---

## 📸 Demonstração

| ☀️ Tema claro | 🌙 Tema escuro |
|:---:|:---:|
| ![Hero claro](docs/screenshots/hero-light.png) | ![Hero escuro](docs/screenshots/hero-dark.png) |

<details>
<summary><b>Ver mais telas</b></summary>

| Serviços | Catálogo |
|:---:|:---:|
| ![Serviços](docs/screenshots/services.png) | ![Catálogo](docs/screenshots/catalog.png) |

| Contato | Mobile |
|:---:|:---:|
| ![Contato](docs/screenshots/contact.png) | ![Mobile](docs/screenshots/mobile.png) |

</details>

---

## ✨ Funcionalidades

| | Recurso | Descrição |
|:---:|---|---|
| 🌗 | **Tema claro/escuro** | Detecta a preferência do sistema e tem toggle na navbar |
| 🧩 | **Seções componentizadas** | Uma seção = um componente `.razor`, fácil de reordenar ou remover |
| 🎨 | **Re-skin em um arquivo** | Paleta e tipografia centralizadas em `LandingTheme.cs` |
| 🏷️ | **Marca centralizada** | Nome, e-mail, WhatsApp e redes em um único `SiteSettings` |
| ✅ | **Formulário validado** | DataAnnotations integradas ao `MudForm` |
| 🎞️ | **Scroll-reveal** | Animações via `IntersectionObserver`, respeitando `prefers-reduced-motion` |
| 📱 | **Responsivo** | Navbar adaptável, barra lateral de contato e botão voltar ao topo |
| 🔌 | **Pronto para API** | Serviços atrás de interfaces, basta trocar a implementação mock |
| 🌐 | **Deploy estático** | Publica em GitHub Pages, Netlify, Vercel, S3 etc. |

---

## 🧭 Fluxo da página

```mermaid
flowchart LR
    A[🦸 Hero] --> B[📊 Stats]
    B --> C[🛠️ Serviços]
    C --> D[🗂️ Catálogo]
    D --> E[🔄 Processo]
    E --> F[💬 Depoimentos]
    F --> G[👥 Equipe]
    G --> H[📣 CTA]
    H --> I[✉️ Contato]
    I --> J[🔻 Footer]
```

---

## ▶️ Como rodar

**Pré-requisito:** [.NET 8 SDK](https://dotnet.microsoft.com/download)

```bash
git clone https://github.com/gu1Amorim/standard-site.git && cd standard-site/LandingPageBase && dotnet run
```

Acesse `http://localhost:5150` (ou `https://localhost:7150` com o perfil https).

**Publicar como site estático:**

```bash
dotnet publish -c Release -o publish
```

Os arquivos ficam em `publish/wwwroot`.

---

## 🎨 Customização

```mermaid
flowchart TD
    Q{O que você quer mudar?}
    Q -->|Nome, e-mail, WhatsApp, redes| P["Program.cs → SiteSettings"]
    Q -->|Cores e fontes| T["LandingTheme.cs + wwwroot/index.html"]
    Q -->|Serviços, catálogo, equipe, depoimentos| C["Services/ContentService.cs"]
    Q -->|Envio do formulário| F["Services/ContactService.cs"]
    Q -->|Estilos finos e animações| S["wwwroot/css/app.css + js/animations.js"]
```

> 💡 Todo o CSS usa as variáveis `--mud-palette-*`, então trocar o tema reflete automaticamente no CSS customizado.

> ⚠️ As imagens de exemplo vêm de `picsum.photos` e `pravatar.cc`. Troque por assets em `wwwroot/` antes de ir para produção.

---

## 🏗️ Arquitetura

```mermaid
flowchart TB
    subgraph UI["🖥️ Apresentação"]
        Home["Pages/Home.razor"]
        Sections["Components/Sections/*"]
        Shared["Components/Shared/*"]
        Layout["Layout/MainLayout.razor"]
    end

    subgraph SVC["⚙️ Serviços"]
        ICS[[IContentService]]
        ICT[[IContactService]]
        CS["ContentService (mock)"]
        CT["ContactService (stub)"]
    end

    subgraph CFG["🧾 Configuração"]
        Settings["SiteSettings"]
        Theme["LandingTheme"]
    end

    Layout --> Home --> Sections
    Layout --> Shared
    Sections --> ICS --> CS
    Sections --> ICT --> CT
    Sections --> Settings
    Layout --> Theme
    CT -.->|"futuro: POST api/contact"| API[(Sua API)]
```

<details>
<summary><b>📁 Estrutura de pastas</b></summary>

```
LandingPageBase/
├── Program.cs              # DI: MudBlazor, SiteSettings, serviços
├── App.razor               # Router
├── LandingTheme.cs         # Paleta + tipografia (MudTheme)
├── Models/
│   ├── ContentModels.cs    # ServiceItem, CatalogItem, ProcessStep...
│   ├── ContactMessage.cs   # Model do formulário (com validação)
│   └── SiteSettings.cs     # Marca, e-mail, WhatsApp, redes
├── Services/
│   ├── IContentService.cs  # Interface de conteúdo
│   ├── ContentService.cs   # Conteúdo mock
│   ├── IContactService.cs  # Interface de envio
│   ├── ContactService.cs   # Stub de envio
│   └── ModelValidator.cs   # DataAnnotations → MudForm
├── Layout/MainLayout.razor # Providers MudBlazor + chrome
├── Pages/Home.razor        # Compõe as seções
├── Components/
│   ├── Sections/           # Hero, Stats, Services, Catalog, Process,
│   │                       # Testimonials, Collaborators, CTA, Contact, Footer
│   └── Shared/             # NavMenu, SideContactBar, ScrollToTop, SectionHeader
└── wwwroot/
    ├── index.html
    ├── css/app.css
    └── js/animations.js
```

</details>

---

## 🧰 Tecnologias

| Tecnologia | Uso |
|---|---|
| **.NET 8** | Runtime e SDK |
| **Blazor WebAssembly** | SPA standalone rodando no navegador |
| **MudBlazor 7.15** | Componentes Material Design e sistema de temas |
| **IntersectionObserver** | Animações de scroll-reveal |
| **Google Fonts** | Space Grotesk (títulos) e Inter (texto) |

---

<div align="center">

Feito por **[Guilherme Amorim](https://github.com/gu1Amorim)** · [LinkedIn](https://linkedin.com/in/gu1amorim)

</div>
