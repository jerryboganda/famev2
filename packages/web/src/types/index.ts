// Re-export all shared types from a central location.
// Individual type definitions live in their respective lib/ files
// (e.g., auth-store.ts, api-client.ts) and are re-exported here for convenience.

export type { User, AuthResponse, RegisterData, LoginData } from "@/lib/auth-store";
export type { ApiError } from "@/lib/api-client";
