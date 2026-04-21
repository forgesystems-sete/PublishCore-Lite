// =============================================================
// PublishCore Lite — Domain Layer
// IBlogPostRepository.cs
//
// Repository contract for blog post data access.
// The Domain defines WHAT is needed; Infrastructure provides HOW.
// This is the core of the Dependency Inversion Principle here.
// =============================================================

using PublishCoreLite.Domain.Entities;

namespace PublishCoreLite.Domain.Interfaces;

/// <summary>
/// Defines the data access contract for blog posts.
///
/// The Application layer depends on this abstraction — never on
/// a concrete data source. Swap JSON for a database by providing
/// a new implementation without touching any business logic.
/// </summary>
public interface IBlogPostRepository
{
    /// <summary>
    /// Returns all published blog posts, ordered newest first.
    /// Draft posts (IsPublished = false) are excluded.
    /// </summary>
    Task<IEnumerable<BlogPost>> GetAllPublishedAsync();

    /// <summary>
    /// Returns a single published post by its URL slug.
    /// Returns null if not found or if the post is unpublished.
    /// </summary>
    /// <param name="slug">URL-friendly identifier (e.g., "my-first-post").</param>
    Task<BlogPost?> GetBySlugAsync(string slug);

    /// <summary>
    /// Returns the N most recent published posts.
    /// Used for the homepage featured section.
    /// </summary>
    /// <param name="count">Maximum number of posts to return.</param>
    Task<IEnumerable<BlogPost>> GetRecentAsync(int count);

    /// <summary>
    /// Returns published posts filtered by a given tag.
    /// Tag comparison is case-insensitive.
    /// </summary>
    /// <param name="tag">The tag label to filter by.</param>
    Task<IEnumerable<BlogPost>> GetByTagAsync(string tag);
}
