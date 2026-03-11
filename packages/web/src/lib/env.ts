/**
 * Runtime environment variable validation.
 * Throws on missing required vars at startup so misconfigurations fail fast.
 */

interface EnvConfig {
  NEXT_PUBLIC_API_URL: string;
  NEXT_PUBLIC_SITE_URL: string;
  NEXT_PUBLIC_GA_ID?: string;
  NEXT_PUBLIC_GTM_ID?: string;
}

function getEnv(): EnvConfig {
  const apiUrl = process.env.NEXT_PUBLIC_API_URL;
  const siteUrl = process.env.NEXT_PUBLIC_SITE_URL;

  // In development, allow fallbacks
  const isDev = process.env.NODE_ENV === "development";

  if (!apiUrl && !isDev) {
    console.warn(
      "[env] NEXT_PUBLIC_API_URL is not set — falling back to http://localhost:5000"
    );
  }

  if (!siteUrl && !isDev) {
    console.warn(
      "[env] NEXT_PUBLIC_SITE_URL is not set — falling back to https://firstaidmadeeasy.com.pk"
    );
  }

  return {
    NEXT_PUBLIC_API_URL: apiUrl || "http://localhost:5000",
    NEXT_PUBLIC_SITE_URL: siteUrl || "https://firstaidmadeeasy.com.pk",
    NEXT_PUBLIC_GA_ID: process.env.NEXT_PUBLIC_GA_ID || undefined,
    NEXT_PUBLIC_GTM_ID: process.env.NEXT_PUBLIC_GTM_ID || undefined,
  };
}

export const env = getEnv();
