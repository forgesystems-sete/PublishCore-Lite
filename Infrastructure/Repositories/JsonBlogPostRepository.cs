// =============================================================
// PublishCore Lite — Infrastructure Layer
// JsonBlogPostRepository.cs
//
// Concrete implementation of IBlogPostRepository that reads
// blog posts from a local JSON file.
//
// To switch data sources (SQLite, PostgreSQL, headless CMS),
// create a new class implementing IBlogPostRepository and update
// the DI registration in Program.cs. Nothing else changes.
// =============================================================

using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using PublishCoreLite.Domain.Entities;
using PublishCoreLite.Domain.Interfaces;

namespace PublishCoreLite.Infrastructure.Repositories;

/// <summary>
/// Reads blog posts from a JSON file at application startup
/// and caches them in memory for the lifetime of the process.
///
/// The JSON file path defaults to Data/posts.json relative to
/// the application root and can be configured in appsettings.json.
///
/// Suitable for:
///   - Static blogs with infrequent post updates
///   - Development and prototyping
///   - Low-traffic sites where a database is overkill
/// </summary>
public class JsonBlogPostRepository : IBlogPostRepository
{
    // Cached post list — loaded once at startup
    private readonly IReadOnlyList<BlogPost> _posts;
    private readonly ILogger<JsonBlogPostRepository> _logger;

    public JsonBlogPostRepository(
        IWebHostEnvironment environment,
        ILogger<JsonBlogPostRepository> logger)
    {
        _logger = logger;
        _posts = LoadPosts(environment.ContentRootPath);
    }

    /// <inheritdoc />
    public Task<IEnumerable<BlogPost>> GetAllPublishedAsync()
    {
        var published = _posts
            .Where(p => p.IsPublished)
            .OrderByDescending(p => p.PublishedDate)
            .AsEnumerable();

        return Task.FromResult(published);
    }

    /// <inheritdoc />
    public Task<BlogPost?> GetBySlugAsync(string slug)
    {
        var post = _posts.FirstOrDefault(p =>
            p.IsPublished &&
            string.Equals(p.Slug, slug, StringComparison.OrdinalIgnoreCase));

        return Task.FromResult(post);
    }

    /// <inheritdoc />
    public Task<IEnumerable<BlogPost>> GetRecentAsync(int count)
    {
        var recent = _posts
            .Where(p => p.IsPublished)
            .OrderByDescending(p => p.PublishedDate)
            .Take(count)
            .AsEnumerable();

        return Task.FromResult(recent);
    }

    /// <inheritdoc />
    public Task<IEnumerable<BlogPost>> GetByTagAsync(string tag)
    {
        var tagged = _posts
            .Where(p => p.IsPublished &&
                        p.Tags.Any(t => string.Equals(t, tag, StringComparison.OrdinalIgnoreCase)))
            .OrderByDescending(p => p.PublishedDate)
            .AsEnumerable();

        return Task.FromResult(tagged);
    }

    // -------------------------------------------------------------------------
    // Private: Load and deserialize JSON
    // -------------------------------------------------------------------------

    /// <summary>
    /// Reads and deserializes posts.json from the Data directory.
    /// Returns an empty list on any IO or parse error, logging the issue.
    /// </summary>
    private IReadOnlyList<BlogPost> LoadPosts(string contentRootPath)
    {
        var filePath = Path.Combine(contentRootPath, "Infrastructure", "Data", "posts.json");

        if (!File.Exists(filePath))
        {
            _logger.LogWarning("posts.json not found at {Path}. No posts will be shown.", filePath);
            return [];
        }

        try
        {
            var json = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            };

            var posts = JsonSerializer.Deserialize<List<BlogPostJson>>(json, options) ?? [];

            _logger.LogInformation("Loaded {Count} posts from {Path}", posts.Count, filePath);

            return posts.Select(p => new BlogPost
            {
                Id = p.Id,
                Title = p.Title,
                Excerpt = p.Excerpt,
                Content = p.Content,
                Author = p.Author,
                PublishedDate = p.PublishedDate,
                Slug = p.Slug,
                Tags = p.Tags.AsReadOnly(),
                IsPublished = p.IsPublished,
                ReadingTimeMinutes = p.ReadingTimeMinutes
            }).ToList().AsReadOnly();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load posts from {Path}", filePath);
            return [];
        }
    }

    // -------------------------------------------------------------------------
    // Private: JSON deserialization shape
    // Using a separate class so the domain entity stays init-only/clean
    // -------------------------------------------------------------------------
    private sealed class BlogPostJson
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Excerpt { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public DateTime PublishedDate { get; set; }
        public string Slug { get; set; } = string.Empty;
        public List<string> Tags { get; set; } = [];
        public bool IsPublished { get; set; }
        public int ReadingTimeMinutes { get; set; }
    }
}
