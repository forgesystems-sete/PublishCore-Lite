// =============================================================
// PublishCore Lite — Application Layer
// BlogPostDto.cs
//
// Data Transfer Objects used between the Application services
// and the Web (UI) layer. DTOs decouple the domain model from
// the view layer — add/remove fields here without touching
// domain entities or repositories.
// =============================================================

namespace PublishCoreLite.Application.DTOs;

/// <summary>
/// Lightweight DTO for displaying a post in the listing/card view.
/// Only includes the fields needed for the blog index page.
/// Avoids sending the full post content to the listing view.
/// </summary>
public record BlogPostSummaryDto(
    string Slug,
    string Title,
    string Excerpt,
    string Author,
    DateTime PublishedDate,
    IReadOnlyList<string> Tags,
    int ReadingTimeMinutes
);

/// <summary>
/// Full DTO for the individual post detail page.
/// Includes all fields required to render a complete post.
/// </summary>
public record BlogPostDetailDto(
    string Slug,
    string Title,
    string Content,
    string Author,
    DateTime PublishedDate,
    IReadOnlyList<string> Tags,
    int ReadingTimeMinutes
);
