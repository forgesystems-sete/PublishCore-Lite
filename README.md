# PublishCore Lite
### Privacy-First Blog Template for .NET

![.NET 8](https://img.shields.io/badge/.NET-8.0_LTS-512BD4?style=flat-square&logo=dotnet)
![License: MIT](https://img.shields.io/badge/License-MIT-blue?style=flat-square)
![No Trackers](https://img.shields.io/badge/Tracking-Zero-green?style=flat-square)
![Zero External Deps](https://img.shields.io/badge/External_Dependencies-0-brightgreen?style=flat-square)

**PublishCore Lite** is a clean, minimal, production-ready blog template built with .NET 8 and Razor Pages. Designed for developers who want a fast, trustworthy starting point — without trackers, external CDNs, or unnecessary complexity.

> *"A blog should do one thing well: deliver content clearly, quickly, and without surveillance."*

---

## Table of Contents

1. [Project Overview](#-project-overview)
2. [Features](#-features)
3. [Tech Stack](#-tech-stack)
4. [Getting Started](#-getting-started)
5. [Project Structure](#-project-structure)
6. [Architecture](#-architecture)
7. [Customization Guide](#-customization-guide)
8. [Privacy Philosophy](#-privacy-philosophy)
9. [UML Class Diagram](#-uml-class-diagram)
10. [Future Improvements](#-future-improvements)
11. [License](#-license)

---

## 📋 Project Overview

PublishCore Lite solves a simple problem: most blog templates either come with too many dependencies, hidden trackers, or architecture that's impossible to extend cleanly.

This template is designed to be:

| Property | Description |
|---|---|
| **Minimal** | Under 600 lines of CSS, zero external packages |
| **Clean** | Layered architecture, SOLID principles, readable code |
| **Privacy-First** | No trackers, no CDN calls, no cookie banners needed |
| **Extensible** | Swap the data source in one line. Add features without rewrites |
| **Sellable** | Professional quality, MIT-licensed, ready for commercial use |

---

## ✨ Features

### Core
- 📄 **Blog listing page** — responsive card grid, newest-first
- 📝 **Post detail page** — clean reading layout with prose typography
- 🏷️ **Tag filtering** — filter posts by tag via URL query params
- 🔤 **About page** — ready to customize
- ❌ **Custom 404 page** — clean, on-brand error handling

### Developer Experience
- ⚙️ **Config-driven branding** — change name, tagline, and color in `appsettings.json`
- 🔌 **Pluggable data source** — swap JSON for SQLite/Postgres in one DI registration
- 🧠 **Reading time calculation** — automatic, based on word count
- 🔒 **Privacy HTTP headers** — set automatically on every response

### UI/UX
- 📱 **Fully responsive** — mobile, tablet, desktop
- ♿ **Accessible** — semantic HTML, skip link, ARIA labels, focus rings
- 🖨️ **Print styles** — clean layout for printing or PDF export
- 🔤 **System font stack** — no font CDN, renders instantly

---

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| Runtime | .NET 8 LTS |
| UI Framework | Razor Pages |
| Styling | Plain CSS (custom properties) |
| Data | Local JSON file (swappable) |
| JavaScript | None (except optional inline theme injection) |
| External CDNs | **None** |
| NuGet Packages | **None** (beyond the SDK) |

---

## 🚀 Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- Any terminal (PowerShell, bash, zsh)

### Quick Start

```bash
# 1. Clone the repository
git clone https://github.com/your-org/publishcore-lite.git
cd publishcore-lite

# 2. Run the application
dotnet run --project PublishCoreLite.csproj

# 3. Open in your browser
# https://localhost:5001  or  http://localhost:5000
```

That's it. No `npm install`. No database setup. No environment variables required.

### First Steps After Running

1. **Rename the blog** — Edit `"SiteName"` in `appsettings.json`
2. **Set your color** — Edit `"ThemeColor"` in `appsettings.json`
3. **Write your first post** — Add an entry to `Infrastructure/Data/posts.json`
4. **Deploy** — Run `dotnet publish -c Release` and upload the output

---

## 📁 Project Structure

```
PublishCoreLite/
│
├── Domain/                          # 🏛️ Core business layer — no dependencies
│   ├── Entities/
│   │   ├── BlogPost.cs              #   Core blog post entity (immutable)
│   │   └── SiteSettings.cs         #   Site configuration model
│   └── Interfaces/
│       └── IBlogPostRepository.cs  #   Data access contract
│
├── Application/                     # 🔧 Use cases and business logic
│   ├── DTOs/
│   │   └── BlogPostDto.cs           #   BlogPostSummaryDto, BlogPostDetailDto
│   └── Services/
│       └── BlogPostService.cs       #   All post-related use cases
│
├── Infrastructure/                  # 🗄️ Data access implementation
│   ├── Data/
│   │   └── posts.json               #   Sample blog posts (your content goes here)
│   └── Repositories/
│       └── JsonBlogPostRepository.cs#   Reads posts.json, caches in memory
│
├── Web/                             # 🌐 Razor Pages UI
│   ├── Pages/
│   │   ├── Index.cshtml             #   Blog listing page (/)
│   │   ├── Index.cshtml.cs          #   Index page model
│   │   ├── About.cshtml             #   About page (/about)
│   │   ├── About.cshtml.cs
│   │   ├── NotFound.cshtml          #   Custom 404 (/not-found)
│   │   ├── _ViewImports.cshtml      #   Global using directives
│   │   ├── _ViewStart.cshtml        #   Default layout assignment
│   │   ├── Posts/
│   │   │   ├── Detail.cshtml        #   Post detail page (/posts/{slug})
│   │   │   └── Detail.cshtml.cs     #   Detail page model
│   │   └── Shared/
│   │       └── _Layout.cshtml       #   Root HTML layout (header + footer)
│   ├── ViewModels/
│   │   └── ViewModels.cs            #   BlogIndexViewModel, BlogPostDetailViewModel
│   ├── wwwroot/
│   │   └── css/
│   │       └── site.css             #   All styles (~600 lines, no dependencies)
│   ├── Program.cs                   #   App entry point, DI registration
│   └── appsettings.json             #   ⭐ Your main configuration file
│
├── docs/
│   └── architecture.puml            #   PlantUML class diagram
│
├── PublishCoreLite.csproj           #   Project file (.NET 8, no extra packages)
├── LICENSE                          #   MIT License
└── README.md                        #   This file
```

---

## 🏗️ Architecture

PublishCore Lite applies a **simplified Clean Architecture** — four clear layers with strict dependency rules.

```
┌─────────────────────────────────────┐
│           Web (Razor Pages)         │  ← Depends on Application
│   Pages · ViewModels · wwwroot      │
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│            Application              │  ← Depends on Domain
│       Services · DTOs               │
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│             Domain                  │  ← No dependencies
│       Entities · Interfaces         │
└─────────────────────────────────────┘
               ▲
┌──────────────┴──────────────────────┐
│           Infrastructure            │  ← Implements Domain interfaces
│     Repositories · Data files       │
└─────────────────────────────────────┘
```

### Layer Responsibilities

| Layer | Responsibility | Depends On |
|---|---|---|
| **Domain** | Business entities and contracts | Nothing |
| **Application** | Use case orchestration, mapping | Domain |
| **Infrastructure** | Data access implementation | Domain |
| **Web** | HTTP handling, rendering | Application |

### Key Design Decisions

**Why `IBlogPostRepository`?**
The `BlogPostService` never directly references `JsonBlogPostRepository`. It depends on the interface. This means switching from JSON to SQLite/PostgreSQL/an API requires changing exactly **one line** in `Program.cs`. Zero other changes.

**Why Records for DTOs?**
C# record types are immutable by default, support structural equality, and are concise. DTOs should never mutate — records enforce this.

**Why `IOptions<SiteSettings>` instead of `IConfiguration`?**
Strongly-typed options provide IntelliSense, validation, and clear documentation of what configuration the app needs. Raw `IConfiguration` string access is fragile and undiscoverable.

---

## 🎨 Customization Guide

### 1. Change Your Site Name, Tagline & Author

Edit `appsettings.json`:

```json
{
  "Site": {
    "SiteName": "Axiom Blog",
    "Tagline": "Thoughts on code, design, and building things.",
    "AuthorName": "Alex Rivera"
  }
}
```

Changes take effect immediately on the next request (no rebuild needed in Development mode).

---

### 2. Change the Theme Color

```json
{
  "Site": {
    "ThemeColor": "#7c3aed",
    "AccentColor": "#6d28d9"
  }
}
```

The color value is injected as a CSS custom property (`--color-primary`) in the `<head>`. All buttons, links, tags, and hover states update automatically.

**Suggested color pairs:**

| Name | ThemeColor | AccentColor |
|---|---|---|
| Blue (default) | `#2563eb` | `#1d4ed8` |
| Violet | `#7c3aed` | `#6d28d9` |
| Emerald | `#059669` | `#047857` |
| Rose | `#e11d48` | `#be123c` |
| Slate | `#475569` | `#334155` |

---

### 3. Add a New Blog Post

Open `Infrastructure/Data/posts.json` and add an entry:

```json
{
  "id": "7",
  "title": "Your Post Title",
  "excerpt": "A short summary shown on the listing page.",
  "content": "<p>Your full post content as HTML.</p>",
  "author": "Your Name",
  "publishedDate": "2025-04-01T09:00:00Z",
  "slug": "your-post-title",
  "tags": ["tag1", "tag2"],
  "isPublished": true,
  "readingTimeMinutes": 0
}
```

> **Tip:** Set `"readingTimeMinutes": 0` to let the template calculate it automatically.  
> **Tip:** Set `"isPublished": false` to save a draft without it appearing publicly.

---

### 4. Add a Custom Font (Zero CDN)

1. Download your font as a `.woff2` file
2. Place it in `Web/wwwroot/fonts/your-font.woff2`
3. Add a `@font-face` at the top of `site.css`:

```css
@font-face {
    font-family: "YourFont";
    src: url("/fonts/your-font.woff2") format("woff2");
    font-display: swap;
}
```

4. Update the `--font-sans` custom property:

```css
:root {
    --font-sans: "YourFont", -apple-system, BlinkMacSystemFont, sans-serif;
}
```

No CDN. No external request. Fully self-hosted.

---

### 5. Switch to a Database (SQLite example)

The entire data layer swap is **3 steps**:

**Step 1 — Add the package**
```bash
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Tools
```

**Step 2 — Create a new repository**
```csharp
// Infrastructure/Repositories/SqliteBlogPostRepository.cs
public class SqliteBlogPostRepository : IBlogPostRepository
{
    private readonly BlogDbContext _db;
    public SqliteBlogPostRepository(BlogDbContext db) => _db = db;

    public async Task<IEnumerable<BlogPost>> GetAllPublishedAsync() =>
        await _db.Posts
            .Where(p => p.IsPublished)
            .OrderByDescending(p => p.PublishedDate)
            .ToListAsync();
    
    // ... implement remaining interface methods
}
```

**Step 3 — Swap the registration in `Program.cs`**
```csharp
// Replace this:
builder.Services.AddSingleton<IBlogPostRepository, JsonBlogPostRepository>();

// With this:
builder.Services.AddScoped<IBlogPostRepository, SqliteBlogPostRepository>();
```

The Domain, Application, and Web layers are **untouched**. This is Clean Architecture working as designed.

---

### 6. Add Navigation Links

Edit `Web/Pages/Shared/_Layout.cshtml`, find the `<nav>` element:

```html
<nav class="site-header__nav" aria-label="Primary navigation">
    <a href="/" class="nav-link">Blog</a>
    <a href="/about" class="nav-link">About</a>
    <a href="/newsletter" class="nav-link">Newsletter</a>  <!-- Add this -->
</nav>
```

---

## 🔒 Privacy Philosophy

> We believe the web is better when it respects its readers.

Most blog templates silently load resources from Google, Facebook, Twitter, Cloudflare, and advertising networks — on every page view, without reader consent.

**PublishCore Lite makes a different choice:**

| Feature | Decision | Reason |
|---|---|---|
| Google Fonts | ❌ Not used | Sends IP to Google on every visit |
| Analytics (GA, Plausible, etc.) | ❌ Not included | Tracks reader behavior |
| CDN-hosted JS/CSS | ❌ Not used | Leaks visitor data to CDN |
| Cookie banner | ✅ Not needed | No tracking = no cookies to consent to |
| External API calls | ❌ None | Everything runs on your server |
| Social embed scripts | ❌ Not included | Widgets call home on load |

**HTTP Headers set on every response:**

```
X-Frame-Options: SAMEORIGIN
X-Content-Type-Options: nosniff
Referrer-Policy: no-referrer
Permissions-Policy: camera=(), microphone=(), geolocation=()
```

**The result:**
- ✅ No GDPR cookie banner required
- ✅ Works perfectly with all ad blockers
- ✅ No data sent to third parties
- ✅ Faster load times (no external round-trips)
- ✅ Reader trust by design

---

## 📐 UML Class Diagram

The full PlantUML source is in `docs/architecture.puml`.  
Render it at [plantuml.com/plantuml](https://www.plantuml.com/plantuml/uml/) or with the PlantUML VSCode extension.

```
┌──────────────────────────────────────────────────────────────┐
│                        DOMAIN LAYER                          │
│  ┌─────────────┐  ┌───────────────┐  ┌──────────────────┐   │
│  │  BlogPost   │  │ SiteSettings  │  │IBlogPostRepo...  │   │
│  │  (entity)   │  │  (entity)     │  │  (interface)     │   │
│  └─────────────┘  └───────────────┘  └────────┬─────────┘   │
└────────────────────────────────────────────────│─────────────┘
                                                 │ implements
┌───────────────────────────────────┐            │
│         INFRASTRUCTURE            │            │
│  ┌────────────────────────────┐   │◄───────────┘
│  │  JsonBlogPostRepository    │   │
│  │  (reads posts.json)        │   │
│  └────────────────────────────┘   │
└───────────────────────────────────┘
                   ▲ injected via DI
┌──────────────────┴────────────────────────────────────────────┐
│                       APPLICATION LAYER                        │
│  ┌──────────────────────────┐  ┌──────────────────────────┐   │
│  │    BlogPostService       │  │  BlogPostSummaryDto      │   │
│  │    (orchestrates)        │──│  BlogPostDetailDto       │   │
│  └──────────────────────────┘  └──────────────────────────┘   │
└───────────────────────────────────────────────────────────────┘
                   ▲ injected
┌──────────────────┴────────────────────────────────────────────┐
│                         WEB LAYER                              │
│  ┌─────────────┐  ┌─────────────┐  ┌────────────────────┐    │
│  │ IndexModel  │  │ DetailModel │  │  ViewModels        │    │
│  │  (/ page)   │  │(/posts/:s)  │  │  (data for views)  │    │
│  └─────────────┘  └─────────────┘  └────────────────────┘    │
└───────────────────────────────────────────────────────────────┘
```

---

## 🔭 Future Improvements

These features are intentionally excluded from the Lite version to keep it minimal. They are natural next steps:

| Feature | Complexity | Notes |
|---|---|---|
| **Pagination** | Low | Use `PostsPerPage` from `SiteSettings` |
| **RSS/Atom feed** | Low | A single Razor Page returning XML |
| **SQLite repository** | Medium | Implement `IBlogPostRepository` with EF Core |
| **Markdown rendering** | Low | Add `Markdig` package, render in service |
| **Search** | Medium | Client-side JSON index or server-side LINQ |
| **Dark mode** | Low | CSS `prefers-color-scheme` media query |
| **Sitemap.xml** | Low | Static or dynamically generated |
| **Draft preview** | Medium | Auth-gated preview route |
| **Comments** | High | Requires either a DB or external service |
| **Admin panel** | High | Full CRUD for posts |

---

## 📜 License

MIT License — see [LICENSE](./LICENSE) for full text.

**In plain English:**
- ✅ Use in commercial products
- ✅ Modify and redistribute  
- ✅ Use for client projects
- 📋 Keep the license notice in distributions

---

## 🙏 Acknowledgements

Built with:
- [.NET 8](https://dotnet.microsoft.com/) by Microsoft
- [Razor Pages](https://learn.microsoft.com/en-us/aspnet/core/razor-pages/) — simple, file-based page routing
- Design system inspired by modern minimal SaaS UI patterns

---

*PublishCore Lite — Clean code. Zero tracking. Ready to ship.*
