"use client";

import { create } from "zustand";
import { apiClient, type ApiError } from "@/lib/api-client";

// ─── Types ──────────────────────────────────────────────────

export interface User {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  fullName: string;
  avatarUrl: string | null;
  roles: string[];
  isOnboarded: boolean;
}

export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
  user: User;
}

export interface RegisterData {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  phoneNumber?: string;
  city?: string;
  country?: string;
  institution?: string;
}

export interface LoginData {
  email: string;
  password: string;
}

// ─── Store ──────────────────────────────────────────────────

interface AuthState {
  user: User | null;
  accessToken: string | null;
  refreshToken: string | null;
  isLoading: boolean;
  error: string | null;

  register: (data: RegisterData) => Promise<boolean>;
  login: (data: LoginData) => Promise<boolean>;
  logout: () => void;
  refreshAuth: () => Promise<boolean>;
  fetchMe: () => Promise<void>;
  clearError: () => void;
}

export const useAuthStore = create<AuthState>((set, get) => ({
  user: null,
  accessToken: typeof window !== "undefined" ? localStorage.getItem("fame_access_token") : null,
  refreshToken: typeof window !== "undefined" ? localStorage.getItem("fame_refresh_token") : null,
  isLoading: false,
  error: null,

  register: async (data) => {
    set({ isLoading: true, error: null });
    try {
      const res = await apiClient.post<AuthResponse>("/api/auth/register", data);
      localStorage.setItem("fame_access_token", res.accessToken);
      localStorage.setItem("fame_refresh_token", res.refreshToken);
      set({
        user: res.user,
        accessToken: res.accessToken,
        refreshToken: res.refreshToken,
        isLoading: false,
      });
      return true;
    } catch (err) {
      const apiErr = err as ApiError;
      set({ error: apiErr.message || "Registration failed", isLoading: false });
      return false;
    }
  },

  login: async (data) => {
    set({ isLoading: true, error: null });
    try {
      const res = await apiClient.post<AuthResponse>("/api/auth/login", data);
      localStorage.setItem("fame_access_token", res.accessToken);
      localStorage.setItem("fame_refresh_token", res.refreshToken);
      set({
        user: res.user,
        accessToken: res.accessToken,
        refreshToken: res.refreshToken,
        isLoading: false,
      });
      return true;
    } catch (err) {
      const apiErr = err as ApiError;
      set({ error: apiErr.message || "Invalid email or password", isLoading: false });
      return false;
    }
  },

  logout: () => {
    localStorage.removeItem("fame_access_token");
    localStorage.removeItem("fame_refresh_token");
    set({ user: null, accessToken: null, refreshToken: null });
  },

  refreshAuth: async () => {
    const { accessToken, refreshToken } = get();
    if (!accessToken || !refreshToken) return false;

    try {
      const res = await apiClient.post<AuthResponse>("/api/auth/refresh", {
        accessToken,
        refreshToken,
      });
      localStorage.setItem("fame_access_token", res.accessToken);
      localStorage.setItem("fame_refresh_token", res.refreshToken);
      set({
        user: res.user,
        accessToken: res.accessToken,
        refreshToken: res.refreshToken,
      });
      return true;
    } catch {
      get().logout();
      return false;
    }
  },

  fetchMe: async () => {
    try {
      const user = await apiClient.get<User>("/api/auth/me");
      set({ user });
    } catch {
      get().logout();
    }
  },

  clearError: () => set({ error: null }),
}));
