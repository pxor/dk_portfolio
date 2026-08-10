# DK Portfolio — Project Guide

A portfolio website for a clothes designer built with **Blazor Server (.NET 9)**, **Entity Framework Core**, and **SQLite**. The site has a public-facing portfolio and an admin panel for the designer to manage content without developer intervention.

---

## Tech Stack

| Layer     | Technology                                  |
|-----------|---------------------------------------------|
| Frontend  | Blazor Server (.NET 9), CSS custom props    |
| Backend   | ASP.NET Core, EF Core 9, Cookie Auth        |
| Database  | SQLite (dev) — swap connection string for PostgreSQL in prod |
| Images    | Local uploads to `wwwroot/uploads/`         |

---

## Project Structure

```
DK_portfolio/
├── flake.nix                         Nix dev environment
├── .envrc                            direnv hook (use flake)
├── DKPortfolio.sln
└── src/
    └── DKPortfolio.Web/
        ├── Program.cs                App bootstrap, DI, auth, endpoints
        ├── appsettings.json          Connection string, admin credentials
        ├── Data/
        │   ├── ApplicationDbContext.cs
        │   ├── DataSeeder.cs         Seeds AboutContent and ContactInfo on first run
        │   └── Models/
        │       ├── Collection.cs
        │       ├── CollectionItem.cs
        │       ├── AboutContent.cs
        │       └── ContactInfo.cs
        ├── Services/
        │   ├── ICollectionService.cs / CollectionService.cs
        │   ├── IContentService.cs / ContentService.cs
        │   └── ImageUploadService.cs
        ├── Components/
        │   ├── App.razor
        │   ├── Routes.razor
        │   ├── _Imports.razor
        │   ├── Layout/
        │   │   ├── MainLayout.razor      Public site layout
        │   │   ├── NavMenu.razor
        │   │   └── AdminLayout.razor     Admin panel layout
        │   └── Pages/
        │       ├── Home.razor
        │       ├── Collections.razor
        │       ├── CollectionDetail.razor
        │       ├── About.razor
        │       ├── Contact.razor
        │       └── Admin/
        │           ├── Login.razor
        │           ├── Dashboard.razor
        │           ├── Collections/Index.razor
        │           ├── Collections/Create.razor
        │           ├── Collections/Edit.razor
        │           ├── About/Edit.razor
        │           └── Contact/Edit.razor
        └── wwwroot/
            ├── css/app.css
            └── uploads/              Designer-uploaded images
```

---

## Running Locally

```bash
# Enter nix dev shell (if not using direnv)
nix develop

# Start the dev server
dotnet run --project src/DKPortfolio.Web

# EF Core migrations (after changing models)
dotnet ef migrations add <MigrationName> --project src/DKPortfolio.Web
dotnet ef database update --project src/DKPortfolio.Web
```

---

## Admin Panel

URL: `http://localhost:5000/admin`

Default credentials are in `appsettings.Development.json`. Change `Admin:Password` before deploying.

The admin panel allows the designer to:
- Add / edit / delete **Collections** (with cover image upload)
- Manage **Collection Items** (images + captions within a collection)
- Edit **About** page content and portrait photo
- Edit **Contact** info (email, Instagram, agency)

---

## Conventions

- **Namespaces**: `DKPortfolio.Web` (root), `DKPortfolio.Web.Data`, `DKPortfolio.Web.Services`
- **Public pages**: Static SSR (no `@rendermode` attribute) for SEO
- **Admin pages**: `@rendermode InteractiveServer` + `@attribute [Authorize(Roles = "Admin")]`
- **Images**: Always stored as relative paths from wwwroot (e.g. `/uploads/abc.jpg`)
- **CSS**: Edit `wwwroot/css/app.css`. Use CSS custom properties defined in `:root`. No utility-first frameworks.
- **Database**: Run `EnsureCreated()` on startup in dev. Add proper EF migrations before production.

---

## Agent Roles

This project uses three specialized agent personas. When invoking Claude for work in this repo, prefix your request with the agent name to get appropriately focused assistance.

---

### Designer Agent

**Invoke with**: "As the Designer Agent, ..."

**Responsibilities**:
- Visual identity, color palette, typography choices
- Layout composition and whitespace decisions
- Collection presentation — grid, masonry, full-bleed layouts
- Hover effects, transitions, animations
- Mobile responsiveness and art direction
- Review of implemented designs against the aesthetic vision

**Design Tokens** (defined in `app.css :root`):
- Background: `#FAF9F6` (ivory)
- Text: `#1A1A1A` (charcoal)
- Accent: `#C4A882` (warm gold)
- Serif: `Cormorant Garamond` (headings, editorial)
- Sans: `Montserrat` (body, labels, navigation)

**When working as Designer Agent**:
- Think in terms of editorial fashion photography presentation
- Prefer whitespace over density
- Typography is the primary design element
- Collections should feel like a digital lookbook

---

### Frontend Specialist Agent

**Invoke with**: "As the Frontend Specialist, ..."

**Responsibilities**:
- Blazor component architecture and composition
- Interactive components (`@rendermode InteractiveServer`)
- CSS implementation of design tokens
- Responsive layouts (CSS Grid, Flexbox)
- Image lazy loading and performance
- Form validation and UX in admin pages
- Blazor lifecycle management (`OnInitializedAsync`, `OnParametersSetAsync`)

**Key patterns**:
- Use `@inject` for services in components
- Use `@bind` for two-way data binding in forms
- Prefer `EditForm` + `DataAnnotationsValidator` for admin forms
- Use `NavigationManager` for programmatic navigation
- CSS files co-located with components use `.razor.css` scoped styles

---

### Backend Specialist Agent

**Invoke with**: "As the Backend Specialist, ..."

**Responsibilities**:
- EF Core model design, relationships, migrations
- Service layer implementation (business logic)
- Cookie authentication and authorization
- Minimal API endpoints (login/logout)
- Image upload handling (`IFormFile`, `IBrowserFile`)
- Database seeding and data integrity
- Configuration management (`appsettings.json`, environment variables)

**Key patterns**:
- Services are `Scoped` lifetime (registered in `Program.cs`)
- Use `ICollectionService` and `IContentService` interfaces for testability
- Admin credentials come from `IConfiguration` — never hardcode them
- Image uploads go to `wwwroot/uploads/` with a GUID filename to avoid collisions
- Use `db.Database.EnsureCreated()` in dev; migrate properly before prod
