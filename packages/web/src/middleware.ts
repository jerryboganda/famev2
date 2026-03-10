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

const protectedPaths = ["/dashboard", "/admin", "/ambassador", "/profile"];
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

  return NextResponse.next();
}

export const config = {
  matcher: [
    "/dashboard/:path*",
    "/admin/:path*",
    "/ambassador/:path*",
    "/profile/:path*",
    "/login",
    "/register",
    "/forgot-password",
  ],
};
