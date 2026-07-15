using MudBlazor;

namespace LandingPageBase;

/// <summary>
/// Tema central da landing page. Todas as cores e fontes saem daqui —
/// altere aqui para "re-skinnar" o site inteiro de uma vez.
/// API compatível com MudBlazor 7.x (PaletteLight / PaletteDark).
/// </summary>
public static class LandingTheme
{
    // Fontes carregadas via Google Fonts em index.html
    private static readonly string[] Display = { "Space Grotesk", "Inter", "Segoe UI", "sans-serif" };
    private static readonly string[] Body = { "Inter", "Segoe UI", "Roboto", "sans-serif" };

    public static readonly MudTheme Theme = new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = "#4F46E5",          // indigo
            PrimaryDarken = "#3730A3",
            PrimaryLighten = "#818CF8",
            Secondary = "#06B6D4",        // cyan
            Tertiary = "#7C3AED",         // violet
            Background = "#FFFFFF",
            BackgroundGray = "#F8FAFC",
            Surface = "#FFFFFF",
            AppbarBackground = "rgba(255,255,255,0.72)",
            AppbarText = "#0F172A",
            DrawerBackground = "#FFFFFF",
            TextPrimary = "#0F172A",      // graphite
            TextSecondary = "#475569",
            ActionDefault = "#64748B",
            Divider = "#E2E8F0",
            Success = "#10B981",
            Info = "#06B6D4",
            Warning = "#F59E0B",
            Error = "#EF4444",
        },
        PaletteDark = new PaletteDark
        {
            Primary = "#818CF8",
            PrimaryDarken = "#4F46E5",
            PrimaryLighten = "#A5B4FC",
            Secondary = "#22D3EE",
            Tertiary = "#A78BFA",
            Black = "#0B1120",
            Background = "#0F172A",       // graphite
            BackgroundGray = "#111C33",
            Surface = "#1E293B",
            AppbarBackground = "rgba(15,23,42,0.72)",
            AppbarText = "#E2E8F0",
            DrawerBackground = "#0F172A",
            TextPrimary = "#F1F5F9",
            TextSecondary = "#94A3B8",
            ActionDefault = "#94A3B8",
            Divider = "#1E293B",
            Success = "#34D399",
            Info = "#22D3EE",
            Warning = "#FBBF24",
            Error = "#F87171",
        },
        Typography = new Typography
        {
            Default = new Default { FontFamily = Body, FontSize = "1rem", LineHeight = 1.6 },
            H1 = new H1 { FontFamily = Display, FontWeight = 700, FontSize = "clamp(2.6rem, 6vw, 4.5rem)", LineHeight = 1.05, LetterSpacing = "-0.02em" },
            H2 = new H2 { FontFamily = Display, FontWeight = 700, FontSize = "clamp(2rem, 4vw, 3rem)", LineHeight = 1.1, LetterSpacing = "-0.015em" },
            H3 = new H3 { FontFamily = Display, FontWeight = 600, FontSize = "clamp(1.6rem, 3vw, 2.2rem)", LineHeight = 1.15 },
            H4 = new H4 { FontFamily = Display, FontWeight = 600, FontSize = "1.5rem", LineHeight = 1.2 },
            H5 = new H5 { FontFamily = Display, FontWeight = 600, FontSize = "1.25rem" },
            H6 = new H6 { FontFamily = Display, FontWeight = 600, FontSize = "1.05rem" },
            Subtitle1 = new Subtitle1 { FontFamily = Body, FontWeight = 500, FontSize = "1.1rem" },
            Body1 = new Body1 { FontFamily = Body, FontSize = "1rem", LineHeight = 1.65 },
            Body2 = new Body2 { FontFamily = Body, FontSize = "0.9rem", LineHeight = 1.6 },
            Button = new Button { FontFamily = Display, FontWeight = 600, TextTransform = "none", LetterSpacing = "0.01em" },
            Caption = new Caption { FontFamily = Body, FontSize = "0.8rem" },
            Overline = new Overline { FontFamily = Display, FontWeight = 600, TextTransform = "uppercase", LetterSpacing = "0.12em" },
        },
        LayoutProperties = new LayoutProperties
        {
            DefaultBorderRadius = "14px",
        },
    };
}
