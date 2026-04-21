// =============================================================
// PublishCore Lite — Application Layer
// BlogPostService.cs
//
// Orchestrates blog post use cases. Sits between the repository
// (infrastructure) and the Web (UI) layer.
//
// Responsibilities:
//   - Fetch data via the repository interface
//   - Map domain entities to DTOs
//   - Apply business logic (sorting, filtering, reading time)
//   - Keep controllers/pages thin
// =============================================================

using PublishCoreLite.Application.DTOs;
using PublishCoreLite.Domain.Interfaces;

namespace PublishCoreLite.Application.Services;

/// <summary>
/// Core application service for blog post operations.
/// All blog-related use cases are coordinated here.
/// Razor Pages inject this service directly.
/// </summary>
public class BlogPostService
{
    private readonly IBlogPostRepository _repository;

    /// <summary>
    /// Constructor injection — the repository is provided by DI.
    /// This class never knows whether data comes from JSON, SQL, etc.
    /// </summary>
    public BlogPostService(IBlogPostRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Gets all published post summaries for the blog listing page.
    /// Posts are ordered by date descending (newest first).
    /// </summary>
    public async Task<IEnumerable<BlogPostSummaryDto>> GetAllPostSummariesAsync()
    {
        var posts = await _repository.GetAllPublishedAsync();

        return posts
            .OrderByDescending(p => p.PublishedDate)
            .Select(MapToSummary);
    }

    /// <summary>
    /// Gets recent posts for the homepage hero or sidebar widget.
    /// </summary>
    /// <param name="count">Number of posts to retrieve (default: 3).</param>
    public async Task<IEnumerable<BlogPostSummaryDto>> GetRecentPostSummariesAsync(int count = 3)
    {
        var posts = await _repository.GetRecentAsync(count);
        return posts.Select(MapToSummary);
    }

    /// <summary>
    /// Gets the full detail of a single post by slug.
    /// Returns null if not found — the page handles the 404.
    /// </summary>
    /// <param name="slug">URL slug of the post.</param>
    public async Task<BlogPostDetailDto?> GetPostDetailAsync(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return null;

        var post = await _repository.GetBySlugAsync(slug.ToLowerInvariant());

        if (post is null)
            return null;

        return new BlogPostDetailDto(
            post.Slug,
            post.Title,
            post.Content,
            post.Author,
            post.PublishedDate,
            post.Tags,
            post.ReadingTimeMinutes > 0
                ? post.ReadingTimeMinutes
                : CalculateReadingTime(post.Content)
        );
    }

    /// <summary>
    /// Gets post summaries filtered by a specific tag.
    /// </summary>
    /// <param name="tag">Tag label (case-insensitive).</param>
    public async Task<IEnumerable<BlogPostSummaryDto>> GetPostsByTagAsync(string tag)
    {
        var posts = await _repository.GetByTagAsync(tag);
        return posts.OrderByDescending(p => p.PublishedDate).Select(MapToSummary);
    }

    // -------------------------------------------------------------------------
    // Private helpers
    // -------------------------------------------------------------------------

    /// <summary>
    /// Maps a BlogPost domain entity to a summary DTO.
    /// Centralised here so all listing views get the same shape.
    /// </summary>
    private static BlogPostSummaryDto MapToSummary(Domain.Entities.BlogPost post) =>
        new(
            post.Slug,
            post.Title,
            post.Excerpt,
            post.Author,
            post.PublishedDate,
            post.Tags,
            post.ReadingTimeMinutes > 0
                ? post.ReadingTimeMinutes
                : CalculateReadingTime(post.Content)
        );

    /// <summary>
    /// Estimates reading time based on average reading speed (200 wpm).
    /// Returns a minimum of 1 minute.
    /// </summary>
    private static int CalculateReadingTime(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return 1;

        var wordCount = content.Split(new char[] { ' ', '\n', '\r', '\t' },
            StringSplitOptions.RemoveEmptyEntries).Length;

        return Math.Max(1, (int)Math.Ceiling(wordCount / 200.0));
    }
}
