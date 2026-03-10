"use client";

import { useEffect } from "react";
import { useAuthStore } from "@/lib/auth-store";
import { useAuthSync } from "@/hooks/use-auth-sync";

/**
 * Root auth provider — syncs cookie flag + fetches user profile on mount.
 * Wrap this around {children} in root layout or a client layout.
 */
export function AuthProvider({ children }: { children: React.ReactNode }) {
  useAuthSync();

  const accessToken = useAuthStore((s) => s.accessToken);
  const user = useAuthStore((s) => s.user);
  const fetchMe = useAuthStore((s) => s.fetchMe);

  useEffect(() => {
    if (accessToken && !user) {
      fetchMe();
    }
  }, [accessToken, user, fetchMe]);

  return <>{children}</>;
}
