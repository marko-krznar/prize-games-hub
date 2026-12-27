# AGENTS.md

Rules for any coding agent working in this repository. Read this file fully before every task.

## Project

Prize Games Hub: a public, read-only catalog of prize games (nagradne igre) in Croatia.
One admin (the owner) logs in; there is no registration and no public user accounts.
Issues are written in Croatian. Code, comments, commit messages and PR titles are in English.
All user-facing UI text is Croatian (hr-HR).

## Stack

- Web: Next.js (App Router), React, TypeScript, Tailwind CSS, shadcn/ui (Radix), Lucide icons, Inter via `next/font`.
- API: ASP.NET Core (.NET 10), minimal APIs, EF Core, PostgreSQL (`pg_trgm`, `unaccent`), xUnit.
- Worker: BackgroundService in the API solution (separate entry point).
- Storage: Cloudflare R2 (S3 compatible). Hosting: Render (EU). CDN/WAF: Cloudflare.

## Repository layout

```
web/                      Next.js app (public site + /admin)
api/
  src/PrizeGames.Api/            HTTP endpoints, DTOs, auth
  src/PrizeGames.Domain/         entities, enums, domain logic
  src/PrizeGames.Infrastructure/ EF Core, migrations, storage, email, LLM clients
  src/PrizeGames.Worker/         background jobs
  tests/PrizeGames.Api.Tests/
docs/
  design/                 DESIGN.md, screen.png, reference.html (visual reference only)
  decisions.md            short log of decisions
.github/                  templates and CI
```

## Commands (run all that apply before opening a PR)

```
cd web && npm ci && npm run lint && npm run typecheck && npm test && npm run build
cd api && dotnet build && dotnet test
# new EF migration:
cd api && dotnet ef migrations add <Name> --project src/PrizeGames.Infrastructure --startup-project src/PrizeGames.Api
```

## Workflow rules

1. Work on exactly one GitHub issue. Branch name: `issue-<number>-<short-slug>`. PR title: `#<number> <issue title>`. PR body contains `Closes #<number>`.
2. Read the whole issue. Touch only the files it lists. If another file must change, say why in the PR description.
3. Follow the existing pattern referenced in the issue ("follow the pattern from #N"). Do not invent a new structure.
4. Write tests for logic first or together with the code. The acceptance criteria in the issue are the tests you must make pass.
5. Run every command above that applies and paste the result summary in the PR.
6. If the change would exceed about 300 changed lines, stop, split it (for example API first, UI second), and comment on the issue.
7. If something is ambiguous or needs a decision, do not guess. Comment on the issue, add the label `needs-human`, and stop.
8. Never: commit secrets or `.env` files, change `render.yaml` or `.github/workflows` unless the issue says so, run migrations against staging or production, force push, add a dependency the issue does not mention (ask first).

## Conventions

- Dates: store UTC; deadlines also keep the local time zone `Europe/Zagreb`. Money: `decimal`, EUR.
- Slugs: lowercase ASCII kebab-case. Transliterate č,ć -> c, š -> s, ž -> z, đ -> dj.
- API: public endpoints are read-only under `/api`; admin endpoints under `/api/admin` require the auth cookie. Use DTOs, never return entities. Errors use Problem Details.
- Public DTOs must never expose internal notes, source snapshots, extraction quotes or review status.
- Web: Server Components by default; add `"use client"` only when needed. Use shadcn/ui components only (no other UI library). Use theme tokens, no hard-coded hex colors. Filters and sorting live in the URL.
- Semantic HTML: game card is `<article>` with a real link, deadlines in `<time datetime>`, one `h1` per page. Short alt texts. Text contrast at least 4.5:1, minimum font size 12px.

## Design reference

Brand primary color is `#335349` (decided by the owner; `#4B6B61` from DESIGN.md is only the lighter `primary-container` variant).

`docs/design/` holds a Stitch prototype (`DESIGN.md`, `screen.png`, `reference.html`). It is a visual reference only. Do not copy its markup (it uses the Tailwind CDN, div-heavy structure and placeholder copy). Placeholder copy on the screenshot is not final text.

## Definition of done

- Acceptance criteria in the issue are met and covered by tests.
- Lint, typecheck, tests and build pass locally and in CI.
- No unrelated changes. PR description lists what changed and how it was verified.
