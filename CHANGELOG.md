# Changelog

All notable changes to the FAME v2 platform.

## [Unreleased] — Week 25+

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
