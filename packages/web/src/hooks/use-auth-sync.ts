"use client";

import { useEffect } from "react";
import { useAuthStore } from "@/lib/auth-store";

/**
 * Syncs auth state to a cookie so middleware can check authentication.
 * localStorage is not available in middleware (Edge Runtime),
 * so we set a simple flag cookie that middleware reads.
 */
export function useAuthSync() {
  const accessToken = useAuthStore((s) => s.accessToken);

  useEffect(() => {
    const isSecure = window.location.protocol === "https:";
    const secureSuffix = isSecure ? "; Secure" : "";
    if (accessToken) {
      document.cookie = `fame_authenticated=1; path=/; SameSite=Lax${secureSuffix}`;
    } else {
      document.cookie =
        "fame_authenticated=; path=/; expires=Thu, 01 Jan 1970 00:00:00 GMT";
    }
  }, [accessToken]);
}
