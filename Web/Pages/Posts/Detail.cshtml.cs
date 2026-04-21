// =============================================================
// PublishCore Lite — Web Layer
// Pages/Posts/Detail.cshtml.cs
//
// Page model for the individual post view (/posts/{slug}).
// Fetches the post by slug; returns 404 if not found.
// =============================================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;
using PublishCoreLite.Application.Services;
using PublishCoreLite.Domain.Entities;
using PublishCoreLite.Web.ViewModels;

namespace PublishCoreLite.Web.Pages.Posts;

/// <summary>
/// Page model for the post detail view (/posts/{slug}).
/// The slug is bound from the route segment via [BindProperty].
/// Returns HTTP 404 if the post is not found or not published.
/// </summary>
public class DetailModel : PageModel
{
    private readonly BlogPostService _blogService;
    private readonly SiteSettings _siteSettings;

    public DetailModel(BlogPostService blogService, IOptions<SiteSettings> siteSettings)
    {
        _blogService = blogService;
        _siteSettings = siteSettings.Value;
    }

    /// <summary>The prepared ViewModel for the post view.</summary>
    public BlogPostDetailViewModel ViewModel { get; private set; } = null!;

    /// <summary>
    /// Handles GET /posts/{slug}.
    /// Slugs are case-insensitive and URL-decoded before lookup.
    /// </summary>
    /// <param name="slug">URL segment identifying the post.</param>
    public async Task<IActionResult> OnGetAsync(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return NotFound();

        var post = await _blogService.GetPostDetailAsync(slug);

        if (post is null)
            return NotFound();

        ViewModel = new BlogPostDetailViewModel
        {
            Post = post,
            SiteSettings = _siteSettings
        };

        return Page();
    }
}
