// =============================================================
// PublishCore Lite — Web Layer
// ViewModels.cs
//
// ViewModels are UI-specific models passed from Razor Page models
// to the .cshtml views. They are separate from DTOs — a ViewModel
// may combine multiple DTOs, add display-only computed properties,
// or reformat values specifically for the view.
// =============================================================

using PublishCoreLite.Application.DTOs;
using PublishCoreLite.Domain.Entities;

namespace PublishCoreLite.Web.ViewModels;

/// <summary>
/// ViewModel for the blog index (listing) page.
/// Contains all posts and site configuration needed by Index.cshtml.
/// </summary>
public class BlogIndexViewModel
{
    /// <summary>All published post summaries, newest first.</summary>
    public IEnumerable<BlogPostSummaryDto> Posts { get; init; } = [];

    /// <summary>Site configuration for meta tags and header.</summary>
    public SiteSettings SiteSettings { get; init; } = new();

    /// <summary>Current active tag filter, or null if no filter is applied.</summary>
    public string? ActiveTag { get; init; }

    /// <summary>True when no posts match the current filter.</summary>
    public bool HasNoPosts => !Posts.Any();
}

/// <summary>
/// ViewModel for the individual post detail page.
/// Contains the full post and site configuration.
/// </summary>
public class BlogPostDetailViewModel
{
    /// <summary>The full detail DTO for the post being viewed.</summary>
    public BlogPostDetailDto Post { get; init; } = null!;

    /// <summary>Site configuration for meta tags and layout.</summary>
    public SiteSettings SiteSettings { get; init; } = new();

    /// <summary>
    /// Formats the published date for display (e.g., "January 20, 2025").
    /// Computed here so the view stays logic-free.
    /// </summary>
    public string FormattedDate => Post.PublishedDate.ToString("MMMM d, yyyy");

    /// <summary>
    /// Returns a comma-separated tag string for the meta keywords tag.
    /// </summary>
    public string TagsMetaString => string.Join(", ", Post.Tags);
}
