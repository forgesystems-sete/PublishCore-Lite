// =============================================================
// PublishCore Lite — Domain Layer
// SiteSettings.cs
//
// Holds site-wide configuration loaded from appsettings.json.
// Keeps configuration concerns in the domain as a plain model.
// =============================================================

namespace PublishCoreLite.Domain.Entities;

/// <summary>
/// Site-level configuration that drives branding, SEO metadata,
/// and optional theming. Values are loaded from appsettings.json
/// under the "Site" section.
/// </summary>
public class SiteSettings
{
    /// <summary>The display name of the blog (e.g., "My Dev Blog").</summary>
    public string SiteName { get; init; } = "PublishCore Lite";

    /// <summary>One-line description used in HTML meta tags.</summary>
    public string Tagline { get; init; } = "A privacy-first blog template";

    /// <summary>Author/owner name shown in footer and meta.</summary>
    public string AuthorName { get; init; } = "Blog Author";

    /// <summary>
    /// Primary theme color as a CSS hex value (e.g., "#2563eb").
    /// Injected as a CSS custom property: --color-primary.
    /// </summary>
    public string ThemeColor { get; init; } = "#2563eb";

    /// <summary>
    /// Accent color for hover states and highlights.
    /// </summary>
    public string AccentColor { get; init; } = "#1d4ed8";

    /// <summary>Footer copyright text. Supports {year} placeholder.</summary>
    public string FooterText { get; init; } = "© {year} PublishCore Lite. All rights reserved.";

    /// <summary>Number of posts shown per page on the listing view.</summary>
    public int PostsPerPage { get; init; } = 6;
}
