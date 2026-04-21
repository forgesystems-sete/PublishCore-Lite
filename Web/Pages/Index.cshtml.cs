// =============================================================
// PublishCore Lite — Web Layer
// Pages/Index.cshtml.cs
//
// Page model for the blog homepage / post listing.
// Handles both the full listing and tag-filtered views.
// Razor Page models should stay thin — delegate logic to services.
// =============================================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;
using PublishCoreLite.Application.Services;
using PublishCoreLite.Domain.Entities;
using PublishCoreLite.Web.ViewModels;

namespace PublishCoreLite.Web.Pages;

/// <summary>
/// Page model for the blog index (/). 
/// Displays all published posts in a card grid layout.
/// Supports optional tag filtering via query string: ?tag=dotnet
/// </summary>
public class IndexModel : PageModel
{
    private readonly BlogPostService _blogService;
    private readonly SiteSettings _siteSettings;

    public IndexModel(BlogPostService blogService, IOptions<SiteSettings> siteSettings)
    {
        _blogService = blogService;
        _siteSettings = siteSettings.Value;
    }

    /// <summary>The prepared ViewModel passed to the Razor view.</summary>
    public BlogIndexViewModel ViewModel { get; private set; } = null!;

    /// <summary>
    /// Handles GET requests. Accepts an optional 'tag' query parameter
    /// to filter posts by category. Returns 404 for invalid tag input.
    /// </summary>
    /// <param name="tag">Optional tag filter (e.g., ?tag=dotnet).</param>
    public async Task<IActionResult> OnGetAsync(string? tag = null)
    {
        IEnumerable<Application.DTOs.BlogPostSummaryDto> posts;

        // Apply tag filter if provided, otherwise get all posts
        if (!string.IsNullOrWhiteSpace(tag))
        {
            posts = await _blogService.GetPostsByTagAsync(tag);
        }
        else
        {
            posts = await _blogService.GetAllPostSummariesAsync();
        }

        ViewModel = new BlogIndexViewModel
        {
            Posts = posts,
            SiteSettings = _siteSettings,
            ActiveTag = tag
        };

        return Page();
    }
}
