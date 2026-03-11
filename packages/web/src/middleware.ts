import { NextResponse } from "next/server";
import type { NextRequest } from "next/server";

/**
 * Route protection middleware.
 * - /admin/* → requires fame_access_token + admin/superadmin role (checked client-side)
 * - /ambassador/* → requires fame_access_token
 * - /dashboard/*, /courses (student), /exams (student), /profile → requires fame_access_token
 * - /login, /register → redirect to /dashboard if already authenticated
 *
 * Note: Role checks are done client-side since JWT is stored in localStorage.
 * This middleware only checks cookie-based token presence for SSR route protection.
 * The actual token is in localStorage and validated client-side.
 */

const protectedPaths = [
  "/dashboard",
  "/admin",
  "/ambassador",
  "/profile",
  "/learn",
  "/exams/take",
  "/exams/results",
  "/certificates",
  "/checkout",
  "/onboarding",
  "/notifications",
  "/settings",
  "/tickets",
];
const authPaths = ["/login", "/register", "/forgot-password"];

function isProtectedPath(pathname: string): boolean {
  return protectedPaths.some((p) => pathname.startsWith(p));
}

function isAuthPath(pathname: string): boolean {
  return authPaths.some((p) => pathname.startsWith(p));
}

export function middleware(request: NextRequest) {
  const { pathname } = request.nextUrl;

  // Check for auth token in cookie (synced from localStorage via client)
  const hasToken = request.cookies.has("fame_authenticated");

  // Redirect unauthenticated users away from protected routes
  if (isProtectedPath(pathname) && !hasToken) {
    const loginUrl = new URL("/login", request.url);
    loginUrl.searchParams.set("callbackUrl", pathname);
    return NextResponse.redirect(loginUrl);
  }

  // Redirect authenticated users away from auth pages
  if (isAuthPath(pathname) && hasToken) {
    return NextResponse.redirect(new URL("/dashboard", request.url));
  }

  // Add security headers to all responses
  const response = NextResponse.next();

  response.headers.set("X-DNS-Prefetch-Control", "on");
  response.headers.set("X-Content-Type-Options", "nosniff");
  response.headers.set("Referrer-Policy", "strict-origin-when-cross-origin");
  response.headers.set("Permissions-Policy", "camera=(), microphone=(), geolocation=(), payment=()");
  response.headers.set("Strict-Transport-Security", "max-age=63072000; includeSubDomains; preload");
  response.headers.set("X-Frame-Options", "SAMEORIGIN");
  response.headers.set(
    "Content-Security-Policy",
    [
      "default-src 'self'",
      "script-src 'self' 'unsafe-inline' 'unsafe-eval' https://www.googletagmanager.com https://www.google-analytics.com",
      "style-src 'self' 'unsafe-inline' https://fonts.googleapis.com",
      "font-src 'self' https://fonts.gstatic.com",
      "img-src 'self' data: blob: https: http:",
      "connect-src 'self' https://www.google-analytics.com https://www.googletagmanager.com https://api.firstaidmadeeasy.com.pk ws: wss:",
      "frame-src 'self' https://www.youtube.com https://www.googletagmanager.com",
      "frame-ancestors 'self'",
      "base-uri 'self'",
      "form-action 'self'",
    ].join("; ")
  );
  return response;
}

export const config = {
  matcher: [
    /*
     * Match all routes except:
     * - _next/static (static files)
     * - _next/image (image optimization)
     * - favicon.ico, favicon.svg (favicons)
     * - public file extensions (svg, png, jpg, etc.)
     */
    "/((?!_next/static|_next/image|favicon\\.ico|favicon\\.svg|.*\\.(?:svg|png|jpg|jpeg|gif|webp|ico)$).*)",
  ],
};

