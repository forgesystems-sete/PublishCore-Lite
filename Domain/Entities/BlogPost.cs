// =============================================================
// PublishCore Lite — Domain Layer
// BlogPost.cs
//
// The core entity of the blog. This is a pure domain object —
// it has no dependencies on infrastructure or UI concerns.
// Represents a single blog post with all its essential fields.
// =============================================================

namespace PublishCoreLite.Domain.Entities;

/// <summary>
/// Represents a single blog post.
/// This is the central domain entity of PublishCore Lite.
/// Keep this pure — no ORM attributes, no framework coupling.
/// </summary>
public class BlogPost
{
    /// <summary>Unique identifier for the post (e.g., GUID or slug-based string).</summary>
    public string Id { get; init; } = string.Empty;

    /// <summary>The post title, shown in cards and the post header.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>
    /// A short excerpt shown on the blog listing page.
    /// Displayed beneath the title in the card layout.
    /// </summary>
    public string Excerpt { get; init; } = string.Empty;

    /// <summary>
    /// The full post body in Markdown or plain HTML.
    /// Rendered on the individual post page.
    /// </summary>
    public string Content { get; init; } = string.Empty;

    /// <summary>The author's display name.</summary>
    public string Author { get; init; } = string.Empty;

    /// <summary>Date the post was published. Used for display and sorting.</summary>
    public DateTime PublishedDate { get; init; }

    /// <summary>
    /// URL-friendly slug derived from the title (e.g., "my-first-post").
    /// Used for routing: /posts/{Slug}
    /// </summary>
    public string Slug { get; init; } = string.Empty;

    /// <summary>Comma-separated tags or a list used for categorization.</summary>
    public IReadOnlyList<string> Tags { get; init; } = [];

    /// <summary>
    /// Indicates whether the post is published and visible to readers.
    /// Draft posts are hidden from all listings.
    /// </summary>
    public bool IsPublished { get; init; }

    /// <summary>
    /// Optional estimated reading time in minutes.
    /// Automatically calculated from content length if not set.
    /// </summary>
    public int ReadingTimeMinutes { get; init; }
}
