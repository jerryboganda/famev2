# Changelog

All notable changes to the FAME v2 platform.

## [Unreleased] — Week 28

### Added
- OG image for social sharing (`public/images/og-default.svg`, 1200×630)
- Google Analytics 4 + GTM integration (gated by `NEXT_PUBLIC_GA_ID` / `NEXT_PUBLIC_GTM_ID` env vars)
- Content-Security-Policy header in middleware
- Environment validation module (`src/lib/env.ts`)
- Central type re-exports (`src/types/index.ts`)
- Central store re-exports (`src/stores/index.ts`)

### Changed
- API client: automatic 401 → token refresh with single-flight deduplication and retry
- Root layout: added `openGraph.images` and `twitter.images` to metadata
- Root layout: integrated `<GoogleAnalytics />`, `<GoogleTagManager />`, and `<GoogleTagManagerNoScript />`
- Middleware: added CSP, X-Frame-Options headers

### Fixed
- Populated empty scaffold directories (`src/components/features/`, `src/components/layout/`)

## Week 27 — 2026-03-11

### Added
- Mobile navigation drawer (`mobile-nav.tsx`) for all 4 layouts
- Public header refactored to client component with responsive hamburger menu
- Created /about, /contact, /privacy, /terms pages (fixes dead footer links)
- PWA SVG icons (192×192, 512×512) in `public/icons/`

### Changed
- Middleware: expanded protected routes to 13 paths, added HSTS header
- Auth cookie: conditional Secure flag on HTTPS
- Font loading: `next/font/google` Inter with `--font-sans` CSS variable
- Sitemap: added about, contact, privacy, terms routes (12 total)
- Manifest: updated to SVG icon references

### Fixed
- Wrapped `useSearchParams` in Suspense boundaries (4 pages)
- `TicketNavIcon` now accepts `className` prop

## [Released] — Week 25-26

### Added
- Global error boundary (`global-error.tsx`) with recovery actions
- Dynamic sitemap generation (`sitemap.ts`) for SEO
- Robots.txt with protected route exclusions
- PWA manifest with app metadata
- SVG favicon
- Loading skeletons for all 5 route groups (auth, student, admin, public, ambassador)
- Health check API endpoint (`/api/health`)
- Toast notification system using Radix UI
- Security headers middleware (X-Content-Type-Options, Referrer-Policy, Permissions-Policy, X-Frame-Options)
- Production Docker Compose override with resource limits
- Nginx reverse proxy configuration with SSL, gzip, caching
- Production deployment script (`ops/deploy.sh`)
- Production environment template (`.env.production.example`)

### Changed
- Enhanced root layout metadata (metadataBase, icons, twitter card, robots, canonical)
- Redesigned landing page with hero, feature grid, testimonials, CTA, footer
- Expanded middleware matcher to cover all routes for security headers
- Updated README with production deployment instructions

## Week 24 — 2026-03-10

### Added
- Admin subscription plans management page
- Admin enrollment management page with status filters
- Extended enrollment API with admin CRUD operations
- `use-admin-plans` hooks for plan management

## Week 23 — 2026-03-10

### Added
- Admin audit logs viewer with multi-dimension filtering
- Admin feature flags management with toggle switches
- Audit Logs and Feature Flags links in admin sidebar

## Week 22 — 2026-03-10

### Added
- Admin certificate template management
- Admin announcement management with audience targeting
- Templates and Announcements admin sidebar links

## Week 21 — 2026-03-09

### Added
- Admin blog management (CRUD)
- Admin FAQ management with categories
- Admin CMS pages with slug management
- Content management sidebar section in admin

## Week 20 — 2026-03-09

### Added
- Public blog with post listing and detail pages
- FAQ page with category tabs and search
- Student certificates page
- Public certificate verification page (`/verify/[code]`)

## Week 19 — 2026-03-09

### Added
- Admin course CRUD management
- Admin exam track management
- Admin user management with role assignment
- Admin payment transaction viewer

## Week 18 — 2026-03-09

### Added
- Pricing page with plan comparison
- Checkout flow with payment processing
- Student onboarding wizard
- Settings page with notification preferences

## Week 17 — 2026-03-09

### Added
- Full-text search palette (Cmd+K) with Meilisearch integration
- Course learning video player with progress tracking

## Week 16 — 2026-03-08

### Added
- Student profile management with avatar upload
- File upload dropzone component
- Support ticket system with threaded replies

## Week 15 — 2026-03-08

### Added
- Real-time notifications via SignalR
- Notification bell component with unread count

## Week 14 — 2026-03-08

### Added
- Checkout flow and payment page
- Ambassador dashboard with referral stats

## Week 13 — 2026-03-07

### Added
- MCQ exam taking interface (timed/tutor modes)
- Exam results review with detailed breakdown
- Course learning player page

## Week 12 — 2026-03-07

### Added
- Student dashboard with stats and recent activity
- Course catalog with search and filters
- Exam browser with track filtering

## Week 11 — 2026-03-07

### Added
- Login page with email/password
- Registration page with form validation
- Forgot password and reset password flows
- Email verification page

## Week 10 — 2026-03-06

### Added
- Next.js 15 frontend scaffold
- App Router layout system with route groups
- Auth store (Zustand) with JWT management
- API client with auto-JWT attachment
- Query provider (TanStack React Query)
- Error boundary component
- Base UI components (Button, Card, Badge, Input, Spinner)

## Weeks 1–9 — Backend Foundation

### Added
- .NET 10 API with modular monolith architecture
- JWT authentication with role-based access
- Catalog module (courses, exam tracks, lectures)
- Assessment module (MCQs, exams, attempts, scoring)
- Enrollment module (plans, subscriptions, progress)
- Payment module (JazzCash, Easypaisa, Stripe)
- Communication module (notifications, tickets, email)
- Certificate module (issuance, verification)
- Ambassador module (referrals, commissions)
- Content module (blog, FAQ, CMS pages)
- Analytics module (audit logs, dashboards)
- Health checks and API hardening
- Docker Compose development stack
